using System;
using static System.Console;
using System.Globalization;
class BookExceptionDemo
{
	static void Main()
	{
		try
		{
			throw new BookException("The Great Gatsby", 19.99, 256);
		}
		catch (BookException ex)
		{
			Console.WriteLine(ex.Message);
		}
	}
}

// Write your code here