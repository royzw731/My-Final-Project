using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class VideosViewModel : BaseViewModel
{
    private VideoModel _selectedVideo;

    public List<VideoModel> Videos { get; } = SampleData.GetVideos();

    public VideoModel SelectedVideo
    {
        get => _selectedVideo;
        set => SetProperty(ref _selectedVideo, value);
    }

    public ICommand SelectVideoCommand { get; }

    public VideosViewModel()
    {
        Title = "סרטוני הדרכה";
        _selectedVideo = Videos[0];
        SelectVideoCommand = new Command<VideoModel>(v =>
        {
            if (v is not null) SelectedVideo = v;
        });
    }
}