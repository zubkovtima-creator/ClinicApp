using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ClinicApp.Models;
using ClinicApp.Services;

namespace ClinicApp.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService;

        public AppointmentsController(IAppointmentService appointmentService, IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _doctorService = doctorService;
        }

        public async Task<IActionResult> Index(DateTime? date)
        {
            if (date == null)
            {
                date = DateTime.Today;
            }

            ViewBag.CurrentDate = date.Value;
            var appointments = await _appointmentService.GetAppointmentsForDateAsync(date.Value);
            return View(appointments);
        }

        public async Task<IActionResult> Create()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();
            
            // Проверяем, есть ли доктора
            if (doctors == null || !doctors.Any())
            {
                TempData["Error"] = "Спочатку додайте лiкаря!";
                return RedirectToAction("Index", "Doctors");
            }

            // Формируем список для выпадающего меню
            var selectList = new List<SelectListItem>();
            foreach (var d in doctors)
            {
                selectList.Add(new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.FullName + " (" + d.Specialization + ")"
                });
            }
            ViewBag.DoctorsSelectList = selectList;

            var model = new Appointment
            {
                AppointmentDateTime = DateTime.Now.AddHours(1)
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                var isAvailable = await _appointmentService.IsSlotAvailableAsync(
                    appointment.DoctorId,
                    appointment.AppointmentDateTime);

                if (!isAvailable)
                {
                    var availableSlot = await _appointmentService.FindAvailableSlotAsync(
                        appointment.DoctorId,
                        appointment.AppointmentDateTime);

                    if (availableSlot.HasValue)
                    {
                        TempData["Info"] = "Слот зайнятий! Запропоновано iнший час: " + availableSlot.Value.ToString("dd.MM.yyyy HH:mm");
                        appointment.AppointmentDateTime = availableSlot.Value;

                        var result = await _appointmentService.CreateAppointmentAsync(appointment);
                        if (result != null)
                        {
                            TempData["Success"] = "Запис створено!";
                            return RedirectToAction(nameof(Index));
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Немає вiльних слотiв для цього лiкаря. Спробуйте вибрати iншу дату.";
                    }
                }
                else
                {
                    var result = await _appointmentService.CreateAppointmentAsync(appointment);
                    if (result != null)
                    {
                        TempData["Success"] = "Запис створено!";
                        return RedirectToAction(nameof(Index));
                    }
                }

                TempData["Error"] = "Помилка при створеннi запису. Спробуйте ще раз.";
            }

            // Если ошибка - перезагружаем список докторов
            var doctors = await _doctorService.GetAllDoctorsAsync();
            var selectList2 = new List<SelectListItem>();
            foreach (var d in doctors)
            {
                selectList2.Add(new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.FullName + " (" + d.Specialization + ")"
                });
            }
            ViewBag.DoctorsSelectList = selectList2;

            return View(appointment);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            var doctors = await _doctorService.GetAllDoctorsAsync();
            var selectList = new List<SelectListItem>();
            foreach (var d in doctors)
            {
                selectList.Add(new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.FullName + " (" + d.Specialization + ")"
                });
            }
            ViewBag.DoctorsSelectList = selectList;

            return View(appointment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var result = await _appointmentService.UpdateAppointmentAsync(id, appointment);
                if (result != null)
                {
                    TempData["Success"] = "Запис перенесено!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    var availableSlot = await _appointmentService.FindAvailableSlotAsync(
                        appointment.DoctorId,
                        appointment.AppointmentDateTime);

                    if (availableSlot.HasValue)
                    {
                        TempData["Info"] = "Цей слот зайнятий! Запропоновано: " + availableSlot.Value.ToString("dd.MM.yyyy HH:mm");
                        appointment.AppointmentDateTime = availableSlot.Value;

                        var updated = await _appointmentService.UpdateAppointmentAsync(id, appointment);
                        if (updated != null)
                        {
                            TempData["Success"] = "Запис перенесено на запропонований слот!";
                            return RedirectToAction(nameof(Index));
                        }
                    }
                    else
                    {
                        TempData["Error"] = "Немає вiльних слотiв на цей день. Спробуйте iншу дату.";
                    }
                }
            }

            var doctors = await _doctorService.GetAllDoctorsAsync();
            var selectList2 = new List<SelectListItem>();
            foreach (var d in doctors)
            {
                selectList2.Add(new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.FullName + " (" + d.Specialization + ")"
                });
            }
            ViewBag.DoctorsSelectList = selectList2;

            return View(appointment);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }
            return View(appointment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deleted = await _appointmentService.DeleteAppointmentAsync(id);
            if (deleted)
            {
                TempData["Success"] = "Запис видалено!";
            }
            else
            {
                TempData["Error"] = "Помилка при видаленнi запису.";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> DoctorAppointments(int doctorId)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(doctorId);
            if (doctor == null)
            {
                return NotFound();
            }

            var appointments = await _appointmentService.GetAppointmentsByDoctorAsync(doctorId);
            ViewBag.DoctorName = doctor.FullName;
            return View(appointments);
        }
    }
}