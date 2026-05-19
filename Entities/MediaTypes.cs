using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MultiMediaStore.Entities {
    public enum MediaTypes {
        [Description("Music Album"), EnumDataType(typeof(int))]
        MusicAlbum = 1,

        [Description("Movie"), EnumDataType(typeof(int))]
        Movie
    }
}
