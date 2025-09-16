using DynamicQueries.Library.ValueObjects;
using DynamicQueries.WebApi.Demo.Datasource;
using DynamicQueries.WebApi.Demo.Entities;

namespace DynamicQueries.WebApi.Demo.Repositories;

public class Repository : IRepository
{
    DataSource[] DataSources =
    [
        new DataSource(
            "pizzas",
            "Catalogo de pizzas",
            typeof(PizzaSpecialDto),
            PizzasDatasource.Pizzas.AsQueryable(),
            [
                new DataSourcePropertyInfo(nameof(PizzaSpecialDto.Id), "Identificador de la pizza", typeof(int)),
                new DataSourcePropertyInfo(nameof(PizzaSpecialDto.Name), "Nombre de la pizza", typeof(string)),
                new DataSourcePropertyInfo(nameof(PizzaSpecialDto.BasePrice), "Precio de la pizza", typeof(double)),
                new DataSourcePropertyInfo(nameof(PizzaSpecialDto.Description), "Descripcoin de la pizza", typeof(string)),
                new DataSourcePropertyInfo(nameof(PizzaSpecialDto.ImageUrl), "Imagen de la pizza", typeof(string))
            ])
    ];
    public IEnumerable<DataSource> GetAllDataSources() => DataSources;
    public Task<IEnumerable<object[]>> GetDataAsync(IQueryable<object[]> queriable) =>
        Task.FromResult<IEnumerable<object[]>>([.. queriable]);
    public DataSource GetDataSourceByName(string name) =>
        DataSources.FirstOrDefault(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}
