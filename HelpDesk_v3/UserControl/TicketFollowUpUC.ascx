<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TicketFollowUpUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.TicketFollowUpUC" %>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Tickets Follow Up</h4>

<dx:ASPxGridView ID="TicketTrackingReport" runat="server" Theme="SoftOrange" Font-Size="X-Small" Width="100%" OnHtmlDataCellPrepared="GridView_HtmlDataCellPrepared">
    <SettingsBehavior AutoExpandAllGroups="True" />

    <Settings VerticalScrollBarMode="Visible" VerticalScrollableHeight="450" />
    <Settings ShowFilterRow="false" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
    <SettingsPager Mode="ShowPager" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="true"></FilterControl>
    </SettingsPopup>
    <SettingsPager PageSize="100" Mode="ShowPager" />

    <SettingsSearchPanel Visible="True" />
    <Toolbars>
        <dx:GridViewToolbar>
            <SettingsAdaptivity Enabled="true" EnableCollapseRootItemsToIcons="true" />
            <Items>
                <dx:GridViewToolbarItem Command="ExportToXls" />
                <dx:GridViewToolbarItem Command="Refresh" />
                <dx:GridViewToolbarItem Command="ClearFilter" />
                <dx:GridViewToolbarItem Command="ClearGrouping" />
                <dx:GridViewToolbarItem Command="ShowCustomizationDialog" />
            </Items>
        </dx:GridViewToolbar>
    </Toolbars>
    <Columns>
        <dx:GridViewDataTextColumn FieldName="Date" Caption="Date" SortOrder="Descending" GroupIndex="0">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="NewTickets" Caption="Tickets" />


        <dx:GridViewDataTextColumn FieldName="OpenTickets" Caption="Open Tickets" />

        <dx:GridViewDataTextColumn FieldName="ResolvedTickets" Caption="Resolved Tickets" />
        <dx:GridViewDataTextColumn FieldName="CompleteTickets" Caption="Complete Tickets" />
        <dx:GridViewDataTextColumn FieldName="LeadTimeFormatted" Caption="Lead Time" CellStyle-ForeColor="Blue">
            <PropertiesTextEdit DisplayFormatString="" />
        </dx:GridViewDataTextColumn>
                        <dx:GridViewDataTextColumn FieldName="DraftTickets" Caption="Draft" />

         <dx:GridViewDataTextColumn FieldName="CreatedTickets" Caption="Created" />
                <dx:GridViewDataTextColumn FieldName="ReopenTicketTickets" Caption="Re-open Ticket" />

        <dx:GridViewDataTextColumn FieldName="InProgressTickets" Caption="In Progress Tickets" />
        <dx:GridViewDataTextColumn FieldName="OnholdTickets" Caption="On hold Tickets" />
        <dx:GridViewDataTextColumn FieldName="DeferredTickets" Caption="Deferred Tickets" />
        <dx:GridViewDataTextColumn FieldName="CanceledTickets" Caption="Canceled Tickets" />
        <dx:GridViewDataTextColumn FieldName="RejectedTickets" Caption="Rejected" />

    </Columns>
    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
</dx:ASPxGridView>