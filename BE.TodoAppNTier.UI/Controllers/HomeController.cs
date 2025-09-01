
using BE.TodoAppNTier.Business.Interfaces;
using BE.TodoAppNTier.Common.ResponseObjects;
using BE.TodoAppNTier.Dtos.WorkDtos;
using BE.TodoAppNTier.UI.Extansions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;

namespace BE.TodoAppNTier.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IWorkService _workService;

        public HomeController(IWorkService workService)
        {
            _workService = workService;

        }

        public async Task<IActionResult> Index()
        {
            var response = await _workService.GetAll();
            return View(response.Data);


        }
        public IActionResult Create()
        {
            return View(new WorkCreateDto());
        }
        [HttpPost]
        public async Task<IActionResult> Create(WorkCreateDto dto)
        {

            var response = await _workService.Create(dto);
            return this.ResponseRedirectToAction(response, "Index");
            //if (response.ResponseType == ResponseType.ValidationErrors)
            //{
            //     foreach (var error in response.ValidationErrors)
            //    {
            //        ModelState.AddModelError(error.PropertyName, error.ErrorMesage);
            //    }
            //    return View(dto);


            //}
            //else
            //{
            //    return RedirectToAction("Index");
            //}



        }
        public async Task<IActionResult> Update(int id)
        {
            var response = await _workService.Find<WorkUpdateDto>(id);
            return this.ResponseView(response);
           // if (response.ResponseType == ResponseType.NotFound)
           // {
           //     return NotFound();
                
           // }
           //return View(response.Data);
                
            
        }
        [HttpPost]

        public async Task<IActionResult> Update(WorkUpdateDto dto)
        {

            var response = await _workService.Update(dto);
            return this.ResponseRedirectToAction(response, "Index");
            //if (response.ResponseType == ResponseType.ValidationErrors)
            //{
            //    foreach (var error in response.ValidationErrors)
            //    {
            //        ModelState.AddModelError(error.PropertyName, error.ErrorMesage);
            //    }
            //    return View(dto);
            //}
            //return RedirectToAction("Index");

        }
        public async Task<IActionResult> Delete(int id)
        {
             var response=await _workService.Remove(id);
            return this.ResponseRedirectToAction(response, "Index");
            //if (response.ResponseType == ResponseType.NotFound)
            //{
            //    return NotFound();
            //}
                
            //return RedirectToAction("Index");
        }
        public  IActionResult NotFound(int code)
        {
                       return View();
        }
    }
}
