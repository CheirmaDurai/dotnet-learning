using StackOverFlow;

class Program
{
    static void Main(string[] args)
    {
        var post = new Post(".NET Core learning", "This is an exercise to learn .NET class concepts and object-oriented programming.");
        Console.WriteLine($"Title: {post.Title}");
        Console.WriteLine($"Description: {post.Description}");
        Console.WriteLine($"Created At: {post.GetCreatedAt()}");
        Console.WriteLine($"Initial Votes: {post.GetVotes()}");
        post.UpVote();
        post.UpVote();
        post.UpVote();
        post.UpVote();
        post.UpVote();
        post.UpVote();
        post.UpVote();
        post.UpVote();
        post.UpVote();
        post.UpVote();
        post.DownVote();
        post.DownVote();
        post.DownVote();
        Console.WriteLine($"Current Votes: {post.GetVotes()}");
    }
}