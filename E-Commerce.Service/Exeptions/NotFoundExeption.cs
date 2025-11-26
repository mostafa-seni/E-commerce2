using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Exeptions;

public abstract class NotFoundExeption(string message) :Exception(message);

public sealed class ProductNotFound(int id) : NotFoundExeption($"The Product With id{id} Is not found");

public sealed class BasketNotFound(string id) : NotFoundExeption($"The Basket With id{id} Is not found");
