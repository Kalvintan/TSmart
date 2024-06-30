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
        private bool isError;
        private bool isBusy;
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

        public bool IsError
        {
            get => isError;
            set
            {
                if (isError != value)
                {
                    isError = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsBusy
        {
            get => isBusy;
            set
            {
                isBusy = value;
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

        public async Task LoadDataAsync(string url, bool edit)
        {
            IsBusy = true;

            try
            {
                bool serverAvailable = true; // Replace with actual server availability check
                if (!serverAvailable)
                {
                    IsServerNotFound = true;
                    IsListViewVisible = false;
                    IsNoRecordsFound = false;
                }
                else
                {
                    try
                    {
                        var response = await _httpClient.GetStringAsync(url);
                        var apiResponse = JsonConvert.DeserializeObject<List<T>>(response);
                        if (apiResponse == null)
                        {
                            Records = [];
                        }
                        else
                        {
                            Records = new List<T>(apiResponse);
                            if (edit && Records.Count == 1)
                            {
                                dynamic editedRecord = apiResponse[0];
                                editedRecord.SaveMode = false;
                                editedRecord.EditMode = true;
                                editedRecord.ImagePath = await DownloadPicture(editedRecord.ImageName.ToString());
                            }
                            else if (!edit && Records.Count == 1)
                            {
                                dynamic editedRecord = apiResponse[0];
                                editedRecord.SaveMode = true;
                                editedRecord.EditMode = false;
                            }

                            if (Records.Count == 0)
                            {
                                IsNoRecordsFound = true;
                                IsListViewVisible = false;
                                IsServerNotFound = false;
                            }
                            else
                            {
                                var downloadTasks = new List<Task>();

                                //foreach (var record in Records)
                                //{
                                //    downloadTasks.Add(Task.Run(async () =>
                                //    {
                                //        dynamic editedRecord = record;
                                //        if (!string.IsNullOrEmpty(editedRecord.ImageName))
                                //        {
                                //            Debug.WriteLine($"Downloading image for record: {editedRecord.ImageName}");
                                //            editedRecord.ImagePath = await DownloadPicture(editedRecord.ImageName.ToString());
                                //            Debug.WriteLine($"Image downloaded to: {editedRecord.ImagePath}");
                                //        }
                                //    }));
                                //}

                                //await Task.WhenAll(downloadTasks);

                                IsListViewVisible = true;
                                IsNoRecordsFound = false;
                                IsServerNotFound = false;
                            }
                        }
                    }
                    catch (HttpRequestException ex)
                    {
                        Debug.WriteLine($"HTTP Request Error: {ex.Message}");
                        IsError = true;
                        IsBusy = false;
                        Records = [];
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"General Error: {ex.Message}");
                        IsError = true;
                        IsBusy = false;
                        Records = [];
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
                IsError = false;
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

        public async Task<string> UploadImageToFlask(string filePath)
        {
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(File.OpenRead(filePath));
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("multipart/form-data");
            content.Add(fileContent, "file", Path.GetFileName(filePath));

            var response = await _httpClient.PostAsync($"{AppConfig.Host}:{AppConfig.Port01}/images/upload", content);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync();
            return responseContent;
        }

        public async Task<string> DownloadPicture(string imageName)
        {
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), imageName);

            if (File.Exists(filePath))
            {
                Debug.WriteLine("Image already exists locally.");
                return filePath;
            }
            else
            {
                string url = $"{AppConfig.Host}:{AppConfig.Port01}/images/download/{imageName}";

                try
                {
                    HttpResponseMessage response = await _httpClient.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        var imageStream = await response.Content.ReadAsStreamAsync();
                        if (imageStream != null)
                        {
                            const int bufferSize = 81920; // 80 KB buffer size
                            using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize, useAsync: true))
                                await imageStream.CopyToAsync(fileStream, bufferSize);

                            return filePath;
                        }
                        else
                        {
                            Debug.WriteLine("Failed to download image.");
                            return string.Empty;
                        }
                    }
                    else
                    {
                        Debug.WriteLine($"Failed to download image: {response.StatusCode}");
                        return string.Empty;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error: {ex.Message}");
                    return string.Empty;
                }
            }
        }



        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
