using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

public class EmployeeController : Controller
{
    private readonly AppDbContext _context;

    public EmployeeController(AppDbContext context)
    {
        _context = context;
    }

    // Employee List
    public IActionResult Index()
    {
        var data = _context.Employees.ToList();
        return View(data);
    }

    // Create Employee (GET)
    public IActionResult Create()
    {
        return View();
    }

    // Create Employee (POST)
    [HttpPost]
    public IActionResult Create(Employee emp)
    {
        _context.Employees.Add(emp);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // Edit Employee (GET)
    public IActionResult Edit(int id)
    {
        var employee = _context.Employees.Find(id);

        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }

    // Edit Employee (POST)
    [HttpPost]
    public IActionResult Edit(Employee emp)
    {
        _context.Employees.Update(emp);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var employee = _context.Employees.Find(id);

        if (employee == null)
        {
            return NotFound();
        }

        return View(employee);
    }
    [HttpPost]
    public IActionResult Delete(Employee emp)
    {
        var employee = _context.Employees.Find(emp.Id);

        if (employee != null)
        {
            _context.Employees.Remove(employee);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}