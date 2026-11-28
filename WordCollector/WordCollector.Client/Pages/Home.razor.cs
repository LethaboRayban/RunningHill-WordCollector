using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using WordCollector.Client.Pages.Shared;
using WordCollector.Shared;
using static System.Net.WebRequestMethods;

namespace WordCollector.Client.Pages;

public partial class Home
{
    [Inject] private HttpClient _http { get; set; } = default!;

    private List<WordEntry> words = new List<WordEntry>();
    private bool isModalVisible;
    private string modalTitle = string.Empty;
    private Dictionary<string, object>? formParameters;
    private string SearchTerm { get; set; } = string.Empty;
    private PaginationState pagination = new() { ItemsPerPage = 10 };
    private bool isLoading = true;
    private string? errorMessage;

    private ConfirmModal deleteDialog = default!;
    private WordEntry? WordToDelete;

    private AddSentenceModal sentenceModal = default!;
    private bool isSaving;

    //filtering
    private IQueryable<WordEntry> FilteredWords => words
       .Where(e => string.IsNullOrWhiteSpace(SearchTerm) ||
                   e.Word.Contains(SearchTerm, StringComparison.OrdinalIgnoreCase))
       .AsQueryable();

    private readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    protected override async Task OnInitializedAsync() => await LoadWords();

    private async Task LoadWords()
    {
        //var url = selectedFilter.HasValue ? $"api/words?type={selectedFilter}" : "api/words";
        try
        {
            isLoading = true;
            words = await _http.GetFromJsonAsync<List<WordEntry>>("api/words", jsonOptions);
        }
        catch (HttpRequestException ex)
        {
            //add logging 
            errorMessage = $"Error fetching data: {ex.Message}";
        }

        catch (Exception ex)
        {
            //add logging
            errorMessage = $"Something went wrong: {ex.Message}";
        }
        finally
        {
            isLoading = false;
        }
    }
    private void ClearSearch()
    {
        SearchTerm = string.Empty;
    }

    private void OpenWordEntryModal(WordEntry? wordToEdit)
    {
        bool isNew = wordToEdit is null;
        modalTitle = isNew ? "Add New Word" : "Edit Word";

        
        var model = isNew
            ? new WordEntry()
            : new WordEntry
            {
                Id = wordToEdit!.Id,
                Word = wordToEdit.Word,
                Type = wordToEdit.Type
            };

        formParameters = new Dictionary<string, object>
        {
            { nameof(WordForm.WordEntry), model },
            { nameof(WordForm.OnValidSave), EventCallback.Factory.Create<WordEntry>(this, HandlWordEntrySaved) }
        };

        isModalVisible = true;
    }

    private async Task HandlWordEntrySaved(WordEntry wordEntry)
    {
        if(wordEntry.Id == 0)
        {
            await CreateWord(wordEntry);

        }
        else
        {
            await EditWord(wordEntry);

        }
    }

    private async Task EditWord(WordEntry wordEntry)
    {
        try
        {
            var editWordResponse = await _http.PutAsJsonAsync("api/words", wordEntry, jsonOptions);
            if (editWordResponse.IsSuccessStatusCode)
            {
                await LoadWords();
            }

        }
        catch (HttpRequestException ex)
        {
            //add logging 
            errorMessage = $"Error fetching data: {ex.Message}";
        }

        catch (Exception ex)
        {
            //add logging
            errorMessage = $"Something went wrong: {ex.Message}";
        }
    }

    private async Task CreateWord(WordEntry wordEntry)
    {
        try
        {
            var createWordResponse = await _http.PostAsJsonAsync("api/words", wordEntry, jsonOptions);

            if (createWordResponse.IsSuccessStatusCode)
            {
                await LoadWords();
            }
        }
        catch (HttpRequestException ex)
        {
            //add logging 
            errorMessage = $"Error fetching data: {ex.Message}";
        }

        catch (Exception ex)
        {
            //add logging
            errorMessage = $"Something went wrong: {ex.Message}";
        }
    }

    private async Task SaveExtractedWordsAsync(List<WordEntry> newWords)
    {
        isSaving = true;

        try
        {
            var response = await _http.PostAsJsonAsync("api/words/batch", newWords);
            if (response.IsSuccessStatusCode)
            {
                sentenceModal.Close();
                //statusMessage = $"Saved {newWords.Count} words.";
                await LoadWords();
            }
            else
            {
                //tatusMessage = "Failed to save words.";
            }
        }
        catch (HttpRequestException ex)
        {
            //add logging 
            errorMessage = $"Error fetching data: {ex.Message}";
        }

        catch (Exception ex)
        {
            //add logging
            errorMessage = $"Something went wrong: {ex.Message}";
        }
        finally
        {
            isSaving = false;
        }
    }

    private void OpenDeleteModal(WordEntry wordToDelete)
    {
        WordToDelete = wordToDelete; 
        deleteDialog.Show(wordToDelete);
    }

    private async Task ConfirmDelete((bool Confirmed, int Id) args)
    {
        if (args.Confirmed)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/words/{args.Id}");

                if (response.IsSuccessStatusCode)
                {
                    //statusMessage = "Word deleted successfully.";
                    await LoadWords(); 
                }
            }
            catch (HttpRequestException ex)
            {
                //add logging 
                errorMessage = $"Error deleting data: {ex.Message}";
            }

            catch (Exception ex)
            {
                //add logging
                errorMessage = $"Something went wrong: {ex.Message}";
            }

        }
    }
}
