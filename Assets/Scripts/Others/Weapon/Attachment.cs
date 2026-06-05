public class Attachment: Item
{
    public AttachmentScriptable attachment { get; private set; }
    public AttachmentType attachmentType { get; private set; }

    public Attachment(AttachmentScriptable attachmentScriptable) : base(attachmentScriptable)
    {
        this.Instantiate(attachmentScriptable);
    }

    public Attachment(AttachmentScriptable attachmentScriptable, WorldItem worldItem): base(attachmentScriptable, worldItem)
    {
        this.Instantiate(attachmentScriptable);
    }

    private void Instantiate(AttachmentScriptable attachmentScriptable)
    {
        this.attachment = attachmentScriptable;
        this.attachmentType = attachmentScriptable.Type;
    }
}
