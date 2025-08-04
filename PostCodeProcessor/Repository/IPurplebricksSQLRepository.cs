using PostCodeProcessor.Models;

namespace PostCodeProcessor.Repository;

public interface IPurplebricksSQLRepository
{
    bool PreviewMode { get; set; }

    void Validate();

    PostCodeEntity GetPostCode(string postCode);
    bool AddPostCode(PostCodeEntity entity);
    bool UpdatePostCode(PostCodeEntity entity);
}
