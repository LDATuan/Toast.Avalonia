using Avalonia.Media;
using ToastAvalonia.ViewModels;

namespace ToastAvalonia.Views.Converters;

internal static class MessageTypeToColorConverter
{
    public static IBrush ConvertToBackground(MessageType messageType)
    {
        return messageType switch
        {
            MessageType.Info => Brush.Parse("#B3E5FC"),      // lighter blue
            MessageType.Success => Brush.Parse("#C8E6C9"),   // lighter green
            MessageType.Warning => Brush.Parse("#FFE0B2"),   // lighter orange
            MessageType.Error => Brush.Parse("#FFCDD2"),     // lighter red
            _ => Brushes.Transparent
        };
    }
    
}