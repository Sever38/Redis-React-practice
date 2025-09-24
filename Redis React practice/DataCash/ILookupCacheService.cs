using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Redis_React_practice.Models.Socks;
using Redis_React_practice.Models;
using Redis_React_practice.Models.Country;
using System.Text.Json;

namespace Redis_React_practice.DataCash
{
	public interface ILookupCacheService
	{
		// Основные методы для справочников
		Task<List<ColorSock>> GetColorSocksAsync();
		Task<List<Countrys>> GetCountrysAsync();
		Task<List<Material>> GetMaterialsAsync();
		Task<List<SizeSocks>> GetSizeSocksAsync();

		// Универсальный метод с поддержкой JsonSerializerOptions
		Task<List<T>> GetCachedDataAsync<T>(string cacheKey,
			Func<Task<List<T>>> dataFactory,
			JsonSerializerOptions? options = null) where T : class;

		// Метод для получения Sock с кастомными настройками
		Task<List<Sock>> GetSocksWithReferencesAsync();
		Task RemoveAsync(string cacheKey);

		Task InvalidateCacheAsync();
	}	
}
