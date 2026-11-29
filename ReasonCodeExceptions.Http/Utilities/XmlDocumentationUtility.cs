using System.Reflection;
using System.Xml.XPath;

namespace ReasonCodeExceptions.Http.Utilities;

internal class XmlDocumentationUtility
{
    public static IDictionary<string, IList<string>> GetExceptionReferences(Assembly assembly)
    {
        return GetExceptionReferences(
            Path.Combine(AppContext.BaseDirectory, $"{assembly.GetName().Name}.xml")
        );
    }
    
    public static IDictionary<string, IList<string>> GetExceptionReferences(string filePath)
    {
        var file = new XPathDocument(filePath);

        var doc = file.CreateNavigator();
        var members = doc.Select("//doc/members/member");

        if (members.Count == 0)
        {
            return new Dictionary<string, IList<string>>();
        }

        var references = new Dictionary<string, IList<string>>();

        while (members.MoveNext())
        {
            var currentMember = members.Current;
            
            if (currentMember == null) continue;

            var memberName = GetTypeStringFromMemberAttribute(currentMember, "name");
            
            if (memberName == null) continue;
            
            var exceptions = currentMember.Select("exception");
            
            if(exceptions.Count == 0) continue;

            while (exceptions.MoveNext())
            {
                var currentException = exceptions.Current;
            
                if (currentException == null) continue;

                var type = GetTypeStringFromMemberAttribute(currentException, "cref");
                
                if(type == null) continue;

                if (!references.ContainsKey(type))
                {
                    references.Add(type, []);
                }
                
                references[type].Add(memberName);
            }
        }

        return references;
    }

    private static string? GetTypeStringFromMemberAttribute(XPathNavigator?  member, string attributeName)
    {
        if(member == null) return null;
        
        var memberName = member.GetAttribute(attributeName, string.Empty);

        if (memberName.StartsWith("M:"))
        {
            memberName = memberName[2..memberName.LastIndexOf('.')];
        } 
        else if (memberName.StartsWith("T:"))
        {
            memberName = memberName[2..];
        }
        
        return memberName;
    }
}