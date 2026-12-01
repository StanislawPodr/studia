using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Lab8.Models;

namespace Lab8.Controllers;

public class HomeController : Controller
{
    private static Random rand = new ();
    private static int n = 30;
    private static int randValue = rand.Next(0, n);
    private static int attempts = 0;

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [Route("Tool/Solve/{a}/{b}/{c}")]
    public IActionResult SquareFun(double a, double b, double c)
    {
        double delta = b * b - 4 * a * c;
        if (delta > 0)
        {
            ViewBag.ResultText = $"x1: {(-b - Math.Sqrt(delta)) / (2 * a)} x2: {(-b + Math.Sqrt(delta)) / (2 * a)}";
            ViewBag.CssClass = "two";
        }
        else if (delta == 0)
        {
            ViewBag.ResultText = $"x0 = {-b / (2*a)}";
            ViewBag.CssClass = "one";
        }
        else
        {
            ViewBag.ResultText = "Nie ma rozwiązania";
            ViewBag.CssClass = "zero";
        }

        return View();
    }

    [Route("Set,{n}")]
    public IActionResult SetN(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("Max rand number should be gt 0");
        }
        HomeController.n = n;
        ViewBag.N = n;
        return View();
    }

    [Route("Draw")]
    public IActionResult DrawValue()
    {
        randValue = rand.Next(0, n);
        return View();
    }
    
    [Route("Guess,{n}")]
    public IActionResult GuessValue(int n)
    {
        if (n > randValue)
        {
            ViewBag.ResultText = "Za dużo!";
            ViewBag.CssClass = "wrong";
            attempts++;
            ViewBag.NoAttempts = attempts;
        }
        else if (n < randValue)
        {
            ViewBag.ResultText = "Za mało!";
            ViewBag.CssClass = "wrong";
            attempts++;
            ViewBag.NoAttempts = attempts;
        }
        else
        {
            ViewBag.ResultText = "Zgadłeś!";
            ViewBag.CssClass = "correct";
            ViewBag.NoAttempts = attempts + 1;
            attempts = 0;
        }
        return View();
    }
}
