<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PendingTKUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.PendingTKUC" %>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Pending Ticket</h4>


<dx:ASPxGridView ID="GridView" runat="server" Theme="SoftOrange" Width="100%"
    KeyFieldName="Ticket_Id" Font-Size="XX-Small" AutoGenerateColumns="False" OnHtmlRowPrepared="GridView_HtmlRowPrepared">
    <SettingsBehavior AutoExpandAllGroups="True" />

    <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Visible" VerticalScrollableHeight="450" />
    <Settings ShowFilterRow="false" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
    <SettingsPager Mode="ShowPager" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="true"></FilterControl>
    </SettingsPopup>
    <SettingsPager PageSize="50" Mode="ShowPager" />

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
        <dx:GridViewDataTextColumn FieldName="Ticket_Id" VisibleIndex="1" Caption="Ticket_ID" ReadOnly="true" Visible="false"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Ticket_NO" Caption="Ticket_NO" ReadOnly="true" SortOrder="Descending" GroupIndex="0"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="BTxt" Caption="Business Unit"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="DeptTxt" Caption="Department"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Requestedby" Caption="Requested By"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="PriorityTxt" Caption="Priority"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="CategoryName" Caption="Category"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="SubCategoryName" Caption="Subcategory"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="IssueTypeName" Caption="Issue Type"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="StateTxt" Caption="State"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Subject" Caption="Subject"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="StartDate" Caption="Start Date">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="DueDate" Caption="Due Date">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Createdby" Caption="CreatedBy" ReadOnly="true"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="CreatedOn" Caption="Created Date" ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Modifyby" Caption="ModifyBy" ReadOnly="true">
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="ModifyOn" Caption="ModifyDate" ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Approvedby" Caption="Approved by" ReadOnly="true"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="ApprovedOn" Caption="Approved On" ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
       <dx:GridViewDataCheckColumn FieldName="IsApproved" Caption="Is Approved"   ></dx:GridViewDataCheckColumn>
            <dx:GridViewDataTextColumn FieldName="Rejectedby" Caption="Rejected by" ReadOnly="true"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="RejectedOn" Caption="Rejected On" ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="AssignedUsersDisplay" Caption="Assigned To"></dx:GridViewDataTextColumn>
    </Columns>
    <ClientSideEvents RowDblClick="function OnRowDoubleClick(s, e) {
                                  var visibleIndex = e.visibleIndex;
                                  var key = s.GetRowKey(visibleIndex);
                                  window.location.href = &quot;TKDetails.aspx?ID=&quot; + key;
                                                          }" />
    <SettingsCustomizationDialog Enabled="true" />

    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
</dx:ASPxGridView>