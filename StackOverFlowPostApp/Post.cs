namespace StackOverFlow;

public class Post
{
    public string Title;
    public string Description;
    private DateTime _createdAt;
    private int _upVotes;
    private int _downVotes;

    public Post(string title, string description)
    {
        Title = title;
        Description = description;
        _createdAt = DateTime.Now;
        _upVotes = 0;
        _downVotes = 0;
    }

    public void UpVote()
    {
        _upVotes ++;
    }

    public void DownVote()
    {
        _downVotes ++;
    }

    public int GetVotes()
    {
        return _upVotes - _downVotes;
    }

    public DateTime GetCreatedAt()
    {
        return _createdAt;
    }
}