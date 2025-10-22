using EmployeeApp.DAL;
using EmployeeApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace EmployeeApp.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDAL _employeeDAL = new EmployeeDAL();

        public async Task<ActionResult> Index()
        {
            var list = await _employeeDAL.GetAllEmployeesAsync();
            return View(list);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<ActionResult> Create(Employee emp)
        {
            if (ModelState.IsValid)
            {
                await _employeeDAL.InsertEmployeeAsync(emp);
                return RedirectToAction("Index");
            }
            return View(emp);
        }

        public async Task<ActionResult> Edit(int id)
        {
            var emp = await _employeeDAL.GetEmployeeByIdAsync(id);
            return View(emp);
        }

        [HttpPost]
        public async Task<ActionResult> Edit(Employee emp)
        {
            if (ModelState.IsValid)
            {
                await _employeeDAL.UpdateEmployeeAsync(emp);
                return RedirectToAction("Index");
            }
            return View(emp);
        }

        public async Task<ActionResult> Delete(int id)
        {
            var emp = await _employeeDAL.GetEmployeeByIdAsync(id);
            return View(emp);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            await _employeeDAL.DeleteEmployeeAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Details(int id)
        {
            var emp = await _employeeDAL.GetEmployeeByIdAsync(id);
            return View(emp);
        }
    }
}