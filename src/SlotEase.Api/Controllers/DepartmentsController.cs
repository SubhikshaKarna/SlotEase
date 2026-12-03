using Microsoft.AspNetCore.Mvc;
using SlotEase.Application.DTOs.Departments;
using SlotEase.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

namespace SlotEase.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>> GetAll()
    {
        var departments = await _departmentService.GetAllAsync();
        return Ok(departments);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<DepartmentDto>> Create(CreateDepartmentDto dto)
    {
        var created = await _departmentService.CreateAsync(dto);
        return Created($"/api/departments/{created.Id}", created);
    }
}