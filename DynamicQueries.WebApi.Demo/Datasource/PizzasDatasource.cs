using DynamicQueries.WebApi.Demo.Entities;

namespace DynamicQueries.WebApi.Demo.Datasource;

public class PizzasDatasource
{
    public static IEnumerable<PizzaSpecialDto> Pizzas =>
        [
            new PizzaSpecialDto(1, "Margherita Clásica", 8.99, "La clásica pizza con salsa de tomate, mozzarella fresca y albahaca", "images/pizzas/margherita.jpg"),
            new PizzaSpecialDto(2, "Pepperoni Picante", 10.99, "Pizza con pepperoni, queso mozzarella y un toque de chile rojo", "images/pizzas/pepperoni.jpg"),
            new PizzaSpecialDto(3, "Hawaiana Tropical", 11.99, "Controversial pero deliciosa: jamón, piña y queso mozzarella", "images/pizzas/hawaiian.jpg"),
            new PizzaSpecialDto(4, "Cuatro Quesos", 12.99, "Mezcla irresistible de mozzarella, gorgonzola, parmesano y fontina", "images/pizzas/four-cheese.jpg"),
            new PizzaSpecialDto(5, "Vegetariana Suprema", 11.49, "Pimiento, champiñones, cebolla, aceitunas y tomate fresco", "images/pizzas/vegetarian.jpg"),
            new PizzaSpecialDto(6, "Barbacoa Especial", 13.99, "Carne de res, pollo, cebolla caramelizada y salsa barbacoa", "images/pizzas/bbq.jpg"),
            new PizzaSpecialDto(7, "Carbonara", 12.49, "Bacon, huevo, queso parmesano y salsa cremosa", "images/pizzas/carbonara.jpg"),
            new PizzaSpecialDto(8, "Diavola", 11.99, "Salame picante, chiles frescos y mozzarella", "images/pizzas/diavola.jpg"),
            new PizzaSpecialDto(9, "Trufa y Champiñón", 14.99, "Champiñones silvestres, aceite de trufa y queso fontina", "images/pizzas/truffle.jpg"),
            new PizzaSpecialDto(10, "Mediterránea", 12.99, "Aceitunas, tomate seco, espinacas y queso feta", "images/pizzas/mediterranean.jpg")
        ];
}
