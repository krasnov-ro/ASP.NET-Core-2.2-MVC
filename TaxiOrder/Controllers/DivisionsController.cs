// Загрузка необходимых пространств имен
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

// Обьявление нового пространства имен 
namespace TaxiOrder.Controllers
{
    [Authorize(Roles = "Admin, Moderator")]
    // Обьявление класса "DivisionsModelsController" унаследованного от класса "Controller"
    // Controller это базовый класс для работы с MVC контроллерами и view 
    public class DivisionsController : Controller
    {
        // Объявляем приватную переменную для чтения "_context" типа "EmployeesContext" 
        private readonly ApplicationContext _context;

        // Объявляем конструктор класса с параметром "context" типа "EmployeesContext"
        public DivisionsController(ApplicationContext context)
        {
            // Переданный параметр "context" присваиваем переменной "_context"
            _context = context;
        }

        // Создается Экшн Index() 
        // То есть метод "Index" типа "IActionResault"
        public async Task<IActionResult> Index()
        {
            return View(await _context.Divisions.OrderBy(p=>p.Name).ToListAsync());
        }

        // Создает асинхронный метод метод "Details" который типа "IActionResault"
        // Метод в качества параметра требует int-вую переменную которая может иметь значение "null"
        // ? - этот знак в конце типа переменной означает что "значимый тип" может принимать значение "null"
        public async Task<IActionResult> Details(int? id)
        {
            // Если id равен null то вернем метод NotFound()
            if (id == null)
            {
                return NotFound();
            }

            // в переменную "division" помещаем результат метода FirstOrDefaultAsync()
            // данные фильтруем с условием что id элемента из базы данных равен id которая 
            // передана в качесве параметра в данный метод
            var division = await _context.Divisions
                .FirstOrDefaultAsync(m => m.Id == id);

            // Если division ничему не равен то вернем метод NotFound()
            if (division == null)
            {
                return NotFound();
            }

            // Во View передаем "division"
            return View(division);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Создается метод "Create" типа "IActionResault"
        // IActionResault принимает контекст действия и выполняет генерацию результата
        public async Task<IActionResult> Create([Bind("Id,Name,Details")] Division division)
        {
            if (ModelState.IsValid)
            {
                _context.Add(division);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(division);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var division = await _context.Divisions.FindAsync(id);
            if (division == null)
            {
                return NotFound();
            }
            return View(division);
        }

        ///GET
        // Представим что мы используем GET метод.Тогда при отправке формы мы перейдем
        // на следующий адрес /login.php? login = Андрей & password = 123
        // согласитесь что так передавать такую информацию совсем не безопасно.Любой может открыть
        // ваш браузер и начиная вводить адрес сайта он из истории может увидеть ваши пароли и логины.

        // А вот если бы мы указали методом POST то мы бы получили следующий запрос: 
        // POST /login.php(login=Андрей&password=123) то что в скобочках было бы скрыто и никак не сохранено в браузере.
        /// POST: DivisionsModels/Create
        [HttpPost]
        // Фильтр ValidateAntiforgeryToken предназначен для противодействия подделке межсайтовых запросов,
        // производя верификацию токенов при обращении к методу действия.
        // Наиболее частым случаем является применение данного фильтра к методам, отвечающим за авторизацию
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Details")] Division division)
        {
            if (id != division.Id)
            {
                return NotFound();
            }
            // Объект ModelState сохраняет все значения, которые пользователь ввел для свойств модели, а также все ошибки,
            // связанные с каждым свойством и с моделью в целом. Если в объекте ModelState имеются какие-нибудь ошибки,
            // то свойство ModelState.IsValid возвратит false
            if (ModelState.IsValid)
            {
                try
                {
                    // 	Начинает отслеживать заданную сущность, который еще не отслеживается, в состоянии «Добавлен», 
                    // так что они будут вставлены в базу данных при вызове SaveChanges().
                    _context.Update(division);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DivisionExists(division.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                // Перенаправляет на index
                return RedirectToAction(nameof(Index));
            }
            // Возвращаем метод View и в параметрах передаем тот параметр который передавался сюда
            return View(division);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }


            var division = await _context.Divisions
                .FirstOrDefaultAsync(m => m.Id == id);
            if (division == null)
            {
                return NotFound();
            }

            return View(division);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Возвращает из базы данных один обьект который указан в FindAsync()
            // в данном случае получается что возвращает "id"
            // и помещает его в переменную divisionsModel
            var division = await _context.Divisions.FindAsync(id);

            // Удаляет из базы данных тот самый элемент который был найден в базе данных
            _context.Divisions.Remove(division);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DivisionExists(int id)
        {
            // Any() позволяет узнать, соответствует ли хотя бы один элемент коллекции определенному условию
            return _context.Divisions.Any(e => e.Id == id);
        }
    }
}
