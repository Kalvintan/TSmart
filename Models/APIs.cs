using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using Newtonsoft.Json;

namespace TSmart.Models
{
    public class APIs<T> : INotifyPropertyChanged
    {
        private readonly string _username;
        private readonly string _password;
        private bool isListViewVisible;
        private bool isServerNotFound;
        private bool isNoRecordsFound;
        private List<T> records;
        public event PropertyChangedEventHandler? PropertyChanged;
        private readonly HttpClient _httpClient = new();

        public APIs()
        {
            _username = "your_username"; ;
            _password = "your_password";
            SetBasicAuth();
        }

        private void SetBasicAuth()
        {
            var authToken = Encoding.ASCII.GetBytes($"{_username}:{_password}");
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(authToken));
        }

        public bool IsListViewVisible
        {
            get => isListViewVisible;
            set
            {
                if (isListViewVisible != value)
                {
                    isListViewVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsServerNotFound
        {
            get => isServerNotFound;
            set
            {
                if (isServerNotFound != value)
                {
                    isServerNotFound = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsNoRecordsFound
        {
            get => isNoRecordsFound;
            set
            {
                if (isNoRecordsFound != value)
                {
                    isNoRecordsFound = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        public List<T> Records
        {
            get => records;
            set
            {
                if (records != value)
                {
                    records = value;
                    OnPropertyChanged();
                }
            }
        }

        public async Task LoadDataAsync(string url)
        {
            IsBusy = true;

            try
            {
                List<T> fetchedRecords = [];

                bool serverAvailable = true; // Replace with actual server availability check
                if (!serverAvailable)
                {
                    IsServerNotFound = true;
                    IsListViewVisible = false;
                    IsNoRecordsFound = false;
                }
                else
                {
                    fetchedRecords = await FetchDataAsync(url);

                    Records = fetchedRecords;

                    if (fetchedRecords.Count == 0)
                    {
                        IsNoRecordsFound = true;
                        IsListViewVisible = false;
                        IsServerNotFound = false;
                    }
                    else
                    {
                        IsListViewVisible = true;
                        IsNoRecordsFound = false;
                        IsServerNotFound = false;
                    }
                }
            }
            catch
            {
                IsServerNotFound = true;
                IsListViewVisible = false;
                IsNoRecordsFound = false;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task<List<T>> FetchDataAsync(string url)
        {
            try
            {
                var response = await _httpClient.GetStringAsync(url);
                var apiResponse = JsonConvert.DeserializeObject<List<T>>(response);

                return apiResponse == null ? ([]) : new List<T>(apiResponse);
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"HTTP Request Error: {ex.Message}");
                return [];
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Error: {ex.Message}");
                return [];
            }
        }

        public async Task<bool> PostDataAsync(string url, T data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    Debug.WriteLine("Data posted successfully");
                    return true;
                }
                else
                {
                    Debug.WriteLine($"Failed to post data: {response.StatusCode}");
                    return false;
                }
            }
            catch (HttpRequestException ex)
            {
                Debug.WriteLine($"HTTP Request Error: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"General Error: {ex.Message}");
                return false;
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
