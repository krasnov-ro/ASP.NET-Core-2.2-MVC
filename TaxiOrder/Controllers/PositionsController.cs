using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaxiOrder.Data;
using TaxiOrder.Models;

namespace TaxiOrder.Controllers
{
    [Authorize(Roles = "Admin, Moderator")]
    public class PositionsController : Controller
    {
        private readonly ApplicationContext _context;
        public PositionsController(ApplicationContext context)
        {
            // В _context хранятся коллекции данных, в которых хранятся данные из таблиц
            _context = context;
        }
        // Вот что представляет собой по сути IActionResult
        //public abstract class ActionResult
        //{
        //    public abstract void ExecuteResult(ControllerContext context);
        //}
        // Ну а async Task<> это конструкция асинхронности
        // GET: PositionModels
        public async Task<IActionResult> Index()
        {
            //  Интерфейс IEnumerable находится в пространстве имен System.Collections.Объект IEnumerable представляет
            //  набор данных в памяти и может перемещаться по этим данным только вперед. Запрос, представленный объектом 
            //  IEnumerable, выполняется немедленно и полностью, поэтому получение данных приложением происходит быстро.
            //  При выполнении запроса IEnumerable загружает все данные, и если нам надо выполнить
            //  их фильтрацию, то сама фильтрация происходит на стороне клиента.
            //  Интерфейс IQueryable располагается в пространстве имен System.Linq. Объект IQueryable
            //  предоставляет удаленный доступ к базе данных и позволяет перемещаться по данным как в
            //  прямом порядке от начала до конца, так и в обратном порядке.В процессе создания запроса, 
            //  возвращаемым объектом которого является IQueryable, происходит оптимизация запроса.
            //  В итоге в процессе его выполнения тратится меньше памяти, меньше пропускной способности сети,
            //  но в то же время он может обрабатываться чуть медленнее, чем запрос, возвращающий объект IEnumerable.
            // Здесь выполняется получение доступа к базе данных, а именно к таблице "Positions"
            // и данные полученные из этой таблицы хранятся в IQueryable, это позволяет 
            // перемещаться по данным как с начала и до конца, так и обратно.
            // _context.Positions указывает на путь, по которому можно обращаться к БД
            IQueryable<Position> position = _context.Positions;
            // Вызов метода View возвращает объект ViewResult.
            // Затем уже ViewResult производит рендеринг определенного представления в ответ.
            // OrderBy(p => p.Name) - отсортирует таблицу "Positions" по возрастанию по полю "Name"
            // И с помощью ToListAsync() возвращаем список извлеченных из коллекции данных
            return View(await _context.Positions
                .OrderBy(p => p.Name)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var position = await _context.Positions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (position == null)
            {
                return NotFound();
            }

            return View(position);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Details")] Position position)
        {
            if (ModelState.IsValid)
            {
                _context.Add(position);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(position);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var position = await _context.Positions.FindAsync(id);
            if (position == null)
            {
                return NotFound();
            }
            return View(position);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Details")] Position position)
        {
            if (id != position.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(position);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PositionExists(position.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(position);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var position = await _context.Positions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (position == null)
            {
                return NotFound();
            }

            return View(position);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var position = await _context.Positions.FindAsync(id);
            _context.Positions.Remove(position);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PositionExists(int id)
        {
            return _context.Positions.Any(e => e.Id == id);
        }
    }
}
