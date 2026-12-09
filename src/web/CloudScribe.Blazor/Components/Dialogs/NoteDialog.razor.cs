using CloudScribe.Blazor.Components.Pages;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using MudBlazor;

namespace CloudScribe.Blazor.Components.Dialogs;

public partial class NoteDialog : ComponentBase
{
    [CascadingParameter] IMudDialogInstance MudDialog { get; set; } = null!;
    [Parameter] public NoteFormModel Model { get; set; } = new();
    private EditContext _editContext = null!;
    
    protected override void OnInitialized()
    {
        _editContext = new EditContext(Model);
    }

    private void Cancel() => MudDialog.Cancel();

    private async Task SubmitAsync()
    {
        if (await _editContext.ValidateAsync())
        {
            MudDialog.Close(DialogResult.Ok(Model));
        }
    }
}