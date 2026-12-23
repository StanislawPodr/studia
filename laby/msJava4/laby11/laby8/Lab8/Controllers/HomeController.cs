using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Lab8.Models;

namespace Lab8.Controllers;

public class HomeController : Controller
{
    private readonly Random rand = new();
    private int N
    {
        get => HttpContext.Session.GetInt32("n") ?? 30;
        set => HttpContext.Session.SetInt32("n", value);
    }
    private int RandValue
    {
        get
        {
            var randvalSess = HttpContext.Session.GetInt32("randval");
            if (randvalSess == null)
            {
                RandValue = rand.Next(0, N);
            }
            return randvalSess ?? RandValue;
        }
        set => HttpContext.Session.SetInt32("randval", value);
    }
    private int Attempts
    {
        get
        {
            var attemptsSess = HttpContext.Session.GetInt32("attempts");
            if (attemptsSess == null)
            {
                Attempts = 0;
            }
            return attemptsSess ?? Attempts;
        }
        set => HttpContext.Session.SetInt32("attempts", value);
    }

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
            ViewBag.ResultText = $"x0 = {-b / (2 * a)}";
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
        this.N = n;
        ViewBag.N = n;
        return View();
    }

    [Route("Draw")]
    public IActionResult DrawValue()
    {
        RandValue = rand.Next(0, N);
        return View();
    }

    [Route("Guess,{n}")]
    public IActionResult GuessValue(int n)
    {
        if (n > RandValue)
        {
            ViewBag.ResultText = "Za dużo!";
            ViewBag.CssClass = "wrong";
            Attempts++;
            ViewBag.NoAttempts = Attempts;
        }
        else if (n < RandValue)
        {
            ViewBag.ResultText = "Za mało!";
            ViewBag.CssClass = "wrong";
            Attempts++;
            ViewBag.NoAttempts = Attempts;
        }
        else
        {
            ViewBag.ResultText = "Zgadłeś!";
            ViewBag.CssClass = "correct";
            ViewBag.NoAttempts = Attempts + 1;
            Attempts = 0;
        }
        return View();
    }
}
