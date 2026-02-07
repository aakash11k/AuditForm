using AuditForm.Models;
using AuditForm.Data;
using AuditForm.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuditForm.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuditFormController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuditFormController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("admin/create/{userId}")]
        public async Task<IActionResult> CreateForm(string userId)
        {
            var form = new AuditFormEntity
            {
                EName = "",
                EId = userId,
                Dep = "",
                Process = "",
                Risk = "",
                Remarks = "",
                Access = true,
                IsSubmitted = false,
                SubmittedTime = DateTime.MinValue
            };

            _context.AuditForms.Add(form);
            await _context.SaveChangesAsync();
            return Ok(form);
        }

        [HttpGet("admin/get")]
        public async Task<IActionResult> GetAll()
        {
            var forms = await _context.AuditForms.ToListAsync();
            return Ok(forms);
        }

        [HttpPut("admin/grant-access/{id}")]
        public async Task<IActionResult> GrantAccess(int id)
        {
            var form = await _context.AuditForms.FindAsync(id);
            if (form == null) return NotFound();

            form.Access = true;
            form.IsSubmitted = false;

            await _context.SaveChangesAsync();
            return Ok(form);
        }

        [HttpPost("user/submit/{id}")]
        public async Task<IActionResult> SubmitForm(int id, [FromBody] AuditFormSubmitDto submittedForm)
        {
            var form = await _context.AuditForms.FindAsync(id);
            if (form == null) return NotFound();
            if (!form.Access) return BadRequest("No Access.");

            form.EName = submittedForm.EName;
            form.Dep = submittedForm.Dep;
            form.Process = submittedForm.Process;
            form.Risk = submittedForm.Risk;
            form.Remarks = submittedForm.Remarks;
            form.IsSubmitted = true;
            form.SubmittedTime = DateTime.Now;
            form.Access = false;

            await _context.SaveChangesAsync();
            return Ok(form);
        }

        [HttpPut("user/edit/{id}")]
        public async Task<IActionResult> EditForm(int id, [FromBody] EditAuditFormDto updatedForm)
        {
            var form = await _context.AuditForms.FindAsync(id);
            if (form == null) return NotFound();
            if (!form.Access) return BadRequest("No access to change");

            form.EName = updatedForm.EName;
            form.Dep = updatedForm.Dep;
            form.Process = updatedForm.Process;
            form.Risk = updatedForm.Risk;
            form.Remarks = updatedForm.Remarks;

            await _context.SaveChangesAsync();
            return Ok(form);
        }

        [HttpGet("user/get/{id}")]
        public async Task<IActionResult> GetForm(int id)
        {
            var form = await _context.AuditForms.FindAsync(id);
            if (form == null) return NotFound();
            return Ok(form);
        }
    }
}
