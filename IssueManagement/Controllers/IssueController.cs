using System.Security.Claims;
using IssueManagement.Services.Interfaces;
using IssueManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace IssueManagement.Controllers;

[Authorize]
public class IssueController : Controller
{
    private readonly IIssueService _issueService;
    private readonly IUserService _userService;

    public IssueController(IIssueService issueService, IUserService userService)
    {
        _issueService = issueService;
        _userService = userService;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var items = await _issueService.GetAllAsync();
        return View(new IssueListViewModel { Items = items });
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new IssueCreateViewModel
        {
            AssignedUserOptions = new SelectList(
                await _userService.GetUserOptionsAsync(), "Id", "DisplayName")
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(IssueCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AssignedUserOptions = new SelectList(
                await _userService.GetUserOptionsAsync(), "Id", "DisplayName");
            return View(model);
        }

        await _issueService.CreateAsync(model, CurrentUserId);
        TempData["SuccessMessage"] = "議題已成功建立，資料已寫入資料庫。";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _issueService.GetForEditAsync(id);
        if (model is null) return NotFound();

        model.AssignedUserOptions = new SelectList(
            await _userService.GetUserOptionsAsync(), "Id", "DisplayName");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, IssueEditViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            model.AssignedUserOptions = new SelectList(
                await _userService.GetUserOptionsAsync(), "Id", "DisplayName");
            return View(model);
        }

        var ok = await _issueService.UpdateAsync(model, CurrentUserId);
        if (!ok) return NotFound();

        TempData["SuccessMessage"] = "議題已成功更新，資料已寫入資料庫。";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _issueService.GetForDeleteAsync(id);
        if (model is null) return NotFound();
        return View(model);
    }

    // 與 GET Delete(int id) 同簽章會 CS0111，故改名並以 ActionName 對應同一路由
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ok = await _issueService.DeleteAsync(id);
        if (!ok) return NotFound();

        TempData["SuccessMessage"] = "議題已成功刪除。";
        return RedirectToAction(nameof(Index));
    }
}
