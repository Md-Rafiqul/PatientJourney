using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using EPiServer.Cms.Shell.UI.ObjectEditing.EditorDescriptors;
using EPiServer.Core;
using EPiServer.DataAbstraction;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;

namespace MySite.Models.Blocks.PatientJourney
{
    [ContentType(
        DisplayName = "Patient Journey",
        GUID = "3f6c2a8e-9b1d-4e57-a0c4-7d2e5f8b1c93",
        Description = "Shows a patient journey as a dotted, numbered step process.",
        GroupName = SystemTabNames.Content)]
    public class PatientJourneyBlock : BlockData
    {
        [CultureSpecific]
        [Display(Name = "Title", Order = 10)]
        public virtual string Title { get; set; }

        // CollectionEditorDescriptor gives editors the add/edit/reorder grid.
        // Each row has a "Show on page" checkbox, which controls what the UI renders.
        [CultureSpecific]
        [Display(Name = "Journey stages", Order = 20,
            Description = "Add every stage. Tick 'Show on page' for the stages to display.")]
        [EditorDescriptor(EditorDescriptorType = typeof(CollectionEditorDescriptor<JourneyStage>))]
        public virtual IList<JourneyStage> Stages { get; set; }

        [Display(Name = "Show dates", Order = 30)]
        public virtual bool ShowDates { get; set; }

        [Display(Name = "Date format", Order = 40,
            Description = ".NET date format string, for example dd MMM yyyy")]
        public virtual string DateFormat { get; set; }

        public override void SetDefaultValues(ContentType contentType)
        {
            base.SetDefaultValues(contentType);
            ShowDates = true;
            DateFormat = "dd MMM yyyy";
        }
    }
}
