using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Application;
using Domain;

namespace Infrastructure
{
    public abstract class JsonRepository<TEntity> : IRepository<TEntity, string> where TEntity : class, IEntity
    {
        protected readonly string filePath;
        protected readonly JsonSerializerOptions options;

        protected JsonRepository(string filePath)
        {
            this.filePath = filePath;

            options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        protected List<TEntity> ReadAll()
        {
            if (!File.Exists(filePath))
                return new List<TEntity>();

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<TEntity>>(json, options) ?? new List<TEntity>();
        }

        protected void WriteAll(List<TEntity> entities)
        {
            var json = JsonSerializer.Serialize(entities, options);
            File.WriteAllText(filePath, json);
        }

        public void Save(TEntity entity)
        {
            var list = ReadAll();
            var index = list.FindIndex(e => e.Id == entity.Id);

            if (index >= 0)
                list[index] = entity;
            else
                list.Add(entity);

            WriteAll(list);
        }

        public void SaveAll(IEnumerable<TEntity> entities)
        {
            var list = ReadAll();

            foreach (var entity in entities)
            {
                var index = list.FindIndex(e => e.Id == entity.Id);

                if (index >= 0)
                    list[index] = entity;
                else
                    list.Add(entity);
            }

            WriteAll(list);
        }

        public TEntity FindById(string id)
        {
            return ReadAll().FirstOrDefault(e => e.Id == id);
        }

        public IReadOnlyList<TEntity> FindAll()
        {
            return ReadAll();
        }

        public IReadOnlyList<TEntity> FindAll(int page, int pageSize)
        {
            return ReadAll()
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        public void DeleteById(string id)
        {
            var list = ReadAll();
            list.RemoveAll(e => e.Id == id);
            WriteAll(list);
        }

        public bool ExistsById(string id)
        {
            return ReadAll().Any(e => e.Id == id);
        }

        public int Count()
        {
            return ReadAll().Count;
        }

        protected IEnumerable<TEntity> FindBy(Func<TEntity, bool> predicate)
        {
            return ReadAll().Where(predicate);
        }

        protected TEntity FindFirstBy(Func<TEntity, bool> predicate)
        {
            return ReadAll().FirstOrDefault(predicate);
        }
    }
}
