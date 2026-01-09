using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SCOLARITEWEB.Data;
using SCOLARITEWEB.Models;

namespace SCOLARITEWEB.Controllers;

public class InscriptionController : Controller
{
    private readonly AppDbContext _context;

    public InscriptionController(AppDbContext context)
    {
        _context = context;
    }

    // FORMULAIRE
    public IActionResult Create()
    {
        ViewBag.Etudiants = _context.Etudiants.ToList();
        ViewBag.Classes = _context.Classes.ToList();
        ViewBag.Annees = _context.AnneesScolaires.ToList();
        return View();
    }

    // ENREGISTREMENT
    [HttpPost]
    public IActionResult Create(Inscription inscription)
    {
        _context.Inscriptions.Add(inscription);
        _context.SaveChanges();
        return RedirectToAction("Liste", new { id = inscription.ClasseId });
    }

    // LISTE PAR CLASSE
    public IActionResult Liste(int id)
    {
        var inscriptions = _context.Inscriptions
            .Include(i => i.Etudiant)
            .Include(i => i.AnneeScolaire)
            .Where(i => i.ClasseId == id)
            .ToList();

        return View(inscriptions);
    }
}
