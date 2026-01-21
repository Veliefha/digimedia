namespace Digimedia.Areas.Admin.Utilities.Extensions
{
    public static class MyValidator
    {
public static bool ValidateType(this IFormFile formfile, string type)
        {
            if(formfile.ContentType.Contains(type))
            {
                return true;
            }
            return false;
        }
        public static bool ValidateSize(this IFormFile formfile, Filesize filesize, int size)
        {
            switch(filesize)
            {

                case Filesize.Kb:
                    return formfile.Length > size * 1024;
                case Filesize.Mb:
                    return formfile.Length > size * 1024 *1024;
                case Filesize.Gb:
                    return formfile.Length > size * 1024 *1024*1024;

            }
            return false;

        }

    }
}
