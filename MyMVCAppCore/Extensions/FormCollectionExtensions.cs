using System.Collections.Specialized;

namespace MyMVCAppCore.Extensions
{
    public static class FormCollectionExtensions
    {
        public static NameValueCollection ToNameValueCollection(this IFormCollection form)
        {
            var nvc = new NameValueCollection();
            foreach (var key in form.Keys)
            {
                nvc.Add(key, form[key].ToString());
            }
            return nvc;
        }
    }
}

