using System;

namespace OOAD
{
    /// <summary>
    /// Implemented by forms that can be hosted inline inside MainForm's content area
    /// instead of being shown as a modal dialog (ShowDialog).
    /// </summary>
    public interface IEmbeddableView
    {
        /// <summary>
        /// Raised when the view's own Exit/Close button is clicked while it is embedded.
        /// MainForm subscribes to this and returns the user to the Home screen instead of
        /// letting the view call Form.Close() on itself (which would just hide it).
        /// </summary>
        event Action RequestClose;

        /// <summary>
        /// Called by MainForm every time the user navigates back to an already-created
        /// embedded view, so it can reload its lists/totals in case the data changed
        /// while another module was active.
        /// </summary>
        void RefreshView();
    }
}