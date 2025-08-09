using Data_Types.Data;
using Data_Types.Models.Entidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Data_Types.Controllers
{
    public class ClientesController : Controller
    {
        private readonly DatosDbContext _dbcontext;
        
        public ClientesController(DatosDbContext dbContext) { 
            _dbcontext = dbContext;
        }

        public async Task<IActionResult> Index()
        {
            
            return View(await _dbcontext.Clientes.ToListAsync());
        }

        public IActionResult Nuevo() { 
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo([Bind("Nombres, Email, Telefono, Direccion, Cedula_RUC, Create_At, Update_At, isDelete")] ClientesModel cliente)
        {
            cliente.Create_At = DateTime.Now;
            cliente.Update_At = DateTime.Now;
            cliente.IsDeleted = false;
            if (ModelState.IsValid) {
                _dbcontext.Add(cliente);
                await _dbcontext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        public IActionResult Editar(int Id)
        {
            var Mcliente = _dbcontext.Clientes.FirstOrDefault(p => p.Id == Id);
            return View(Mcliente);
        }

        [HttpPost]
        public async Task<IActionResult> Editar([Bind("Id, Nombres, Email, Telefono, Direccion, Cedula_RUC, Create_At, Update_At, isDelete")] ClientesModel cliente)
        {
            if (ModelState.IsValid)
            {
                var Mcliente = _dbcontext.Clientes.FirstOrDefault(p => p.Id == cliente.Id);

                if (Mcliente != null)
                {
                    Mcliente.Nombres = cliente.Nombres;
                    Mcliente.Email = cliente.Email;
                    Mcliente.Telefono= cliente.Telefono;
                    Mcliente.Direccion = cliente.Direccion;
                    Mcliente.Cedula_RUC = cliente.Cedula_RUC;
                    Mcliente.Update_At = DateTime.Now;
                    Mcliente.IsDeleted = false;
                    await _dbcontext.SaveChangesAsync();
                }
                return RedirectToAction("Index");
            }
            return View(cliente);
        }

        public IActionResult VerDetalle(int Id)
        {
            var Mcliente = _dbcontext.Clientes.FirstOrDefault(p => p.Id == Id);
            return View(Mcliente);
        }

        public IActionResult Eliminar(int Id)
        {
            var Mcliente = _dbcontext.Clientes.FirstOrDefault(p => p.Id == Id);
            return View(Mcliente);
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar([Bind("Id")] ClientesModel cliente)
        {
            var Mcliente = _dbcontext.Clientes.FirstOrDefault(p => p.Id == cliente.Id);

            if (Mcliente != null)
            {
                Mcliente.Update_At = DateTime.Now;
                Mcliente.IsDeleted = true;
                await _dbcontext.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(cliente);
        }


    }
}
