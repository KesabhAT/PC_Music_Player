using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PC_Music_Player.Service;
using TagLib;

namespace PC_Music_Player.ViewModels;

public partial class AudioViewModel : ViewModelBase
{
    public string Label { get; set; }
    public string tag_Title { get => _tag_Title ?? Label; set => _tag_Title = value; }
    private string? _tag_Title;

    public Bitmap tag_AlbumArt { get => _tag_AlbumArt ?? Default_Album_Art; set => _tag_AlbumArt = value; }
    private Bitmap? _tag_AlbumArt;
    private static readonly Bitmap Default_Album_Art = Bitmap.DecodeToWidth(AssetLoader.Open(new Uri("avares://PC_Music_Player/Assets/default-album-art.png")),200);

    public string FilePath { get; set; }

    public LinkedListNode<AudioViewModel> LLNAudio { get; set; } = null!;

    [ObservableProperty]
    public partial string Background { get; set; } = "White";
    public Action<AudioViewModel>? PlayAudio { get; set; }

    public Action<AudioViewModel>? RemoveAudio { get; set; }
    
    public AudioViewModel(string Label, string FilePath)
    {
        this.Label = Label;
        this.FilePath = FilePath;

        string? extension = Path.GetExtension(FilePath)?.TrimStart('.').ToLowerInvariant();
        if ( !string.IsNullOrEmpty(extension) && FileTypes.AvailableTypes.ContainsKey($"taglib/{extension}"))
        {
            try
            {
                var tfile = TagLib.File.Create(FilePath);

                if (!string.IsNullOrWhiteSpace(tfile.Tag.Title))
                {
                    _tag_Title = (tfile.Tag.Performers.Count() > 0 ? tfile.Tag.Performers.Aggregate((c, n) => c + " & " + n) + "-" : "")
                        + tfile.Tag.Title;
                }
                if(tfile.Tag.Pictures != null && tfile.Tag.Pictures.Length > 0)
                {
                    IPicture picture = tfile.Tag.Pictures.FirstOrDefault(p => p.Type == PictureType.FrontCover) ?? tfile.Tag.Pictures[0];
                    using (var memorystream = new MemoryStream(picture.Data.Data))
                    {
                        _tag_AlbumArt = Bitmap.DecodeToWidth(memorystream, 200);
                    }
                }
            }
            catch (UnsupportedFormatException)
            {

            }
        }

        
    }

    [RelayCommand]
    private void Play()
    {
        PlayAudio?.Invoke(this);
    }


    [RelayCommand]
    private void Remove()
    {
        _tag_AlbumArt?.Dispose();
        RemoveAudio?.Invoke(this);
        // Console.WriteLine($"Button '{Label}' was clicked");
    }

}