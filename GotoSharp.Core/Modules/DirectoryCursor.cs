namespace GotoPP;

internal sealed class DirectoryCursor
{
    private string[] entries=[];
    private int index=-1;
    private string Current=>!IsFinished?entries[index]:string.Empty;
    public bool IsFinished=>index<0||index>=entries.Length;
    public string Name=>Path.GetFileName(Current);
    public bool IsDirectory=>!IsFinished&&Directory.Exists(Current);
    public double ModifiedTime=>IsFinished?0d:new DateTimeOffset(File.GetLastWriteTimeUtc(Current)).ToUnixTimeSeconds();
    public double Length=>IsFinished||IsDirectory?0d:new FileInfo(Current).Length;
    public void FindFirst(string directory)
    {
        try{entries=Directory.GetFileSystemEntries(directory).Where(path=>Path.GetFileName(path) is not ("." or "..")).ToArray();}
        catch(DirectoryNotFoundException){entries=[];}catch(UnauthorizedAccessException){entries=[];}
        index=entries.Length==0?entries.Length:0;
    }
    public void FindNext(){if(!IsFinished)index++;}
}
