namespace Task2;

public class Post
{
    public string Title{get;set;}="";
    public string Description{get;set;}="";
    public int LikeCount{get;set;}
    public List<string> Comments {get;set;}
    public bool IsPublished;

    public void Publish()
    {
        Console.WriteLine("The post is published.");
        IsPublished = true;
    }
    public void Like()
    {
        LikeCount++;
    }

    public void Comment(string message)
    {
        Comments.Add(message);
    }

    public void GetPost()
    {
        Console.WriteLine($"{Title}  {Description}  number of Likes: {LikeCount}");
    }


}
