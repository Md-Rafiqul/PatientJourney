using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using EPiServer.Core;
using EPiServer.PlugIn;
using EPiServer.Shell.ObjectEditing;

namespace MySite.Models.Blocks.PatientJourney
{
    /// <summary>
    /// One stage in a patient journey. Stored inside a PropertyList on PatientJourneyBlock,
    /// so editors manage stages in a table-style editor, with no separate content items.
    /// </summary>
    public class JourneyStage
    {
        [Display(Name = "Heading", Order = 10)]
        [Required]
        public virtual string Heading { get; set; }

        [Display(Name = "Date", Order = 20)]
        public virtual DateTime? Date { get; set; }

        // Stored as a string (the enum name) because PropertyList items are serialised to JSON
        // and SelectOne values are strings. The controller parses it back to the enum.
        [Display(Name = "Status", Order = 30)]
        [SelectOne(SelectionFactoryType = typeof(EnumSelectionFactory<JourneyStageStatus>))]
        public virtual string Status { get; set; }

        // The checkbox editors tick to include this stage in the UI.
        [Display(Name = "Show on page", Order = 40)]
        public virtual bool Show { get; set; }
    }

    public enum JourneyStageStatus
    {
        Upcoming = 0,
        Current = 1,
        Completed = 2
    }

    /// <summary>
    /// Registers IList&lt;JourneyStage&gt; as a property type Episerver can store.
    /// You need one of these for every PropertyList item type.
    /// </summary>
    [PropertyDefinitionTypePlugIn]
    public class JourneyStageListProperty : PropertyList<JourneyStage>
    {
    }

    /// <summary>
    /// Reusable selection factory that turns any enum into a dropdown for SelectOne or SelectMany.
    /// </summary>
    public class EnumSelectionFactory<TEnum> : ISelectionFactory where TEnum : struct
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return Enum.GetNames(typeof(TEnum))
                .Select(name => new SelectItem { Text = name, Value = name });
        }
    }
}
