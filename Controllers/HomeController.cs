using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission6.Models;
using SQLitePCL;

namespace Mission6.Controllers;

// Main controller
public class HomeController : Controller
{
    private MovieContext _context;
    
    public HomeController(MovieContext temp)
    {
        _context = temp;
    }
    
    // Home Page
    public IActionResult Index()
    {
        return View();
    }

    // Get to Know You Page
    public IActionResult Get2Know()
    {
        return View();
    }

    // Get and Post for the AddMovie View
    [HttpGet]
    public IActionResult AddMovie()
    {
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
        
        return View("AddMovie", new Movie());
    }
    
    [HttpPost]
    public IActionResult AddMovie(Movie response)
    {
        // Validate the Model
        if (ModelState.IsValid)
        {
            _context.Movies.Add(response);
            _context.SaveChanges();
            
            // Pass the form info to the Confirmation view
            return View("Confirmation", response);
        }
        else
        {
            // Return them the same page if not validated (with error messages)
            ViewBag.Categories = _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();
            
            return View(response);
        }
    }

    
    public IActionResult ViewMovies()
    {
        // Grab all movie
        var allMovies = _context.Movies
            .Include(x => x.Category)
            .OrderBy(x => x.Title)  // Handle possible NULL titles
            .ToList();
    
        return View(allMovies);
    }

    [HttpGet]
    public IActionResult EditMovie(int id)
    {
        // Grab the movie based on MovieId
        var movie2Edit = _context.Movies
            .Include(x => x.Category)
            .Single(x => x.MovieId == id);
        
        // Pass all the categories too 
        ViewBag.Categories = _context.Categories
            .OrderBy(x => x.CategoryName)
            .ToList();
        
        // Send it all to the view
        return View("EditMovie", movie2Edit);
    }

    [HttpPost]
    public IActionResult EditMovie(Movie updatedMovie)
    {
        // Validate again
        if (ModelState.IsValid)
        {
            // Update the record if validation is good 
            _context.Update(updatedMovie);
            _context.SaveChanges();
        
            return RedirectToAction("ViewMovies");
        }
        else
        {
            // Send it back w/ViewBag if not validated
            ViewBag.Categories = _context.Categories
                .OrderBy(x => x.CategoryName)
                .ToList();
        
            return View("EditMovie", updatedMovie);
        }
    }

    public IActionResult DeleteMovie(int id)
    {
        // Delete based on MovieId
        var DeletedMovie = _context.Movies
            .Single(x => x.MovieId == id);
        _context.Movies.Remove(DeletedMovie);
        _context.SaveChanges();
        
        // Redirect to see all the Movies
        return RedirectToAction("ViewMovies");
    }
}