using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Task5;

public static class Notices
{
    public static void Notify(this ITempDataDictionary tempData, string text, string style = "alert-success")
    {
        tempData["Notice"] = text;
        tempData["NoticeStyle"] = style;
    }
}
