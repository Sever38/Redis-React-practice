using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Redis_React_practice;
using Redis_React_practice.Models.Country;
using Redis_React_practice.Models.Socks;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

public class LookupCacheService : ILookupCacheService
{
	private readonly IDistributedCache _cache;
	private readonly IServiceScopeFactory _scopeFactory;
	private readonly ILogger<LookupCacheService> _logger;
	private readonly SemaphoreSlim _semaphore = new(1, 1);
	private readonly Stopwatch _stopwatch = new();

	// Конфигурация предопределенных ключей
	private readonly string[] _predefinedKeys = {
		"colors", "countrys", "materials", "sizes", "socks_with_references"
	};

	public LookupCacheService(
		IDistributedCache cache,
		IServiceScopeFactory scopeFactory,
		ILogger<LookupCacheService> logger)
	{
		_cache = cache;
		_scopeFactory = scopeFactory;
		_logger = logger;
	}

	// Реализации методов получения данных
	public async Task<List<ColorSock>> GetColorSocksAsync()
		=> await GetCachedDataAsync("colors",
			async context => await context.ColorSock.AsNoTracking().ToListAsync());

	public async Task<List<Redis_React_practice.Models.Country.Countrys>> GetCountrysAsync()
		=> await GetCachedDataAsync("countrys",
			async context => await context.Countrys.AsNoTracking().ToListAsync());

	public async Task<List<Material>> GetMaterialsAsync()
		=> await GetCachedDataAsync("materials",
			async context => await context.Material.AsNoTracking().ToListAsync());

	public async Task<List<SizeSocks>> GetSizeSocksAsync()
		=> await GetCachedDataAsync("sizes",
			async context => await context.SizeSocks.AsNoTracking().ToListAsync());

	public async Task<List<Sock>> GetSocksWithReferencesAsync()
	{
		var options = new JsonSerializerOptions
		{
			ReferenceHandler = ReferenceHandler.IgnoreCycles,
			PropertyNameCaseInsensitive = true,
			MaxDepth = 10,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
		};

		return await GetCachedDataAsync("socks_with_references",
			async context => await context.Socks
				.Include(s => s.ColorSock)
				.Include(s => s.Countrys)
				.Include(s => s.Material)
				.Include(s => s.SizeSocks)
				.AsNoTracking()
				.ToListAsync(),
			options);
	}

	public async Task<List<T>> GetCachedDataAsync<T>(
		string cacheKey,
		Func<ApplicationContext, Task<List<T>>> dataFactory,
		JsonSerializerOptions? options = null) where T : class
	{
		var fullCacheKey = GetCacheKey(cacheKey);
		options ??= new JsonSerializerOptions();

		long cacheReadTime = 0;
		long dbLoadTime = 0;
		long cacheWriteTime = 0;
		long deserializeTime = 0;
		bool fromCache = false;
		List<T>? result = null;

		//  ПОПЫТКА ЧТЕНИЯ ИЗ КЭША 
		try
		{
			_stopwatch.Restart();
			var cachedData = await _cache.GetStringAsync(fullCacheKey);
			_stopwatch.Stop();
			cacheReadTime = _stopwatch.ElapsedMilliseconds;

			if (!string.IsNullOrEmpty(cachedData))
			{
				_stopwatch.Restart();
				result = JsonSerializer.Deserialize<List<T>>(cachedData, options)
						 ?? new List<T>();
				_stopwatch.Stop();
				deserializeTime = _stopwatch.ElapsedMilliseconds;

				fromCache = true;
				LogPerformance(true, cacheKey, cacheReadTime, 0, 0, deserializeTime);
				return result;
			}
		}
		catch (Exception ex)
		{
			_stopwatch.Stop();
			cacheReadTime = _stopwatch.ElapsedMilliseconds;
			_logger.LogError(ex,
				"Error reading cache for key: {Key} (time: {Time}ms)",
				cacheKey, cacheReadTime);
		}

		//  ЗАГРУЗКА ИЗ БАЗЫ ДАННЫХ 
		await _semaphore.WaitAsync();
		try
		{
			// Двойная проверка кэша после получения блокировки
			_stopwatch.Restart();
			var recheckData = await _cache.GetStringAsync(fullCacheKey);
			_stopwatch.Stop();
			var recheckTime = _stopwatch.ElapsedMilliseconds;
			cacheReadTime += recheckTime;

			if (!string.IsNullOrEmpty(recheckData))
			{
				_stopwatch.Restart();
				result = JsonSerializer.Deserialize<List<T>>(recheckData, options)
						 ?? new List<T>();
				_stopwatch.Stop();
				deserializeTime = _stopwatch.ElapsedMilliseconds;

				fromCache = true;
				LogPerformance(true, cacheKey, cacheReadTime, 0, 0, deserializeTime, recheckTime);
				return result;
			}

			// Загрузка данных из БД
			using (var scope = _scopeFactory.CreateScope())
			{
				var context = scope.ServiceProvider.GetRequiredService<ApplicationContext>();

				try
				{
					_stopwatch.Restart();
					result = await dataFactory(context);
					_stopwatch.Stop();
					dbLoadTime = _stopwatch.ElapsedMilliseconds;
				}
				catch (Exception ex)
				{
					_stopwatch.Stop();
					dbLoadTime = _stopwatch.ElapsedMilliseconds;
					_logger.LogError(ex,
						"DB load failed for key: {Key} (time: {Time}ms)",
						cacheKey, dbLoadTime);
					return new List<T>();
				}
			}

			// Кэширование результата
			try
			{
				_stopwatch.Restart();
				var serialized = JsonSerializer.Serialize(result, options);
				await _cache.SetStringAsync(
					fullCacheKey,
					serialized,
					new DistributedCacheEntryOptions
					{
						AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
					});
				_stopwatch.Stop();
				cacheWriteTime = _stopwatch.ElapsedMilliseconds;
			}
			catch (Exception ex)
			{
				_stopwatch.Stop();
				cacheWriteTime = _stopwatch.ElapsedMilliseconds;
				_logger.LogError(ex,
					"Caching failed for key: {Key} (time: {Time}ms)",
					cacheKey, cacheWriteTime);
			}

			// Логирование производительности для промаха кэша
			LogPerformance(false, cacheKey, cacheReadTime, dbLoadTime, cacheWriteTime, 0);

			return result;
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private void LogPerformance(bool isHit, string key,
							   long cacheReadTime, long dbLoadTime,
							   long cacheWriteTime, long deserializeTime,
							   long recheckTime = 0)
	{
		var totalTime = cacheReadTime + deserializeTime + dbLoadTime + cacheWriteTime;
		var logMessage = $"[PERF] {(isHit ? "HIT" : "MISS")} {key}\n" +
						 $"  Total:    {FormatTime(totalTime)}\n" +
						 $"  Read:     {FormatTime(cacheReadTime)} ({(recheckTime > 0 ? $"initial: {FormatTime(cacheReadTime - recheckTime)}, recheck: {FormatTime(recheckTime)}" : "single")})\n" +
						 (isHit ? $"  Deser:    {FormatTime(deserializeTime)}\n" : "") +
						 (!isHit ? $"  DB load:  {FormatTime(dbLoadTime)}\n" : "") +
						 (!isHit ? $"  Cache wr: {FormatTime(cacheWriteTime)}" : "");

		if (isHit)
		{
			_logger.LogInformation(logMessage);
		}
		else if (totalTime > 500) // Долгие операции отмечаем как warning
		{
			_logger.LogWarning(logMessage);
		}
		else
		{
			_logger.LogInformation(logMessage);
		}
	}

	private string FormatTime(long ms)
	{
		if (ms < 1) return "<1ms";
		if (ms < 1000) return $"{ms}ms";
		return $"{(ms / 1000.0):0.000}s";
	}

	public async Task RemoveAsync(string cacheKey)
	{
		try
		{
			var fullKey = GetCacheKey(cacheKey);
			await _cache.RemoveAsync(fullKey);
			_logger.LogInformation("Cache removed for key: {Key}", cacheKey);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Error removing cache for key: {Key}", cacheKey);
		}
	}

	public async Task InvalidateCacheAsync()
	{
		_logger.LogInformation("Invalidating all caches");
		var tasks = _predefinedKeys
			.Select(RemoveAsync)
			.ToArray();

		await Task.WhenAll(tasks);
	}

	public async Task RefreshAsync(string cacheKey)
	{
		await RemoveAsync(cacheKey);
		_logger.LogInformation("Cache refreshed for key: {Key}", cacheKey);
	}

	private static string GetCacheKey(string key) => $"lookup_{key}";
}

public interface ILookupCacheService
{
	Task<List<ColorSock>> GetColorSocksAsync();
	Task<List<Countrys>> GetCountrysAsync();
	Task<List<Material>> GetMaterialsAsync();
	Task<List<SizeSocks>> GetSizeSocksAsync();
	Task<List<Sock>> GetSocksWithReferencesAsync();
	Task RemoveAsync(string cacheKey);
	Task InvalidateCacheAsync();
	Task RefreshAsync(string cacheKey);
}