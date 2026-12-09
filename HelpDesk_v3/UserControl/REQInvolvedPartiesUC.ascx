<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="REQInvolvedPartiesUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.REQInvolvedPartiesUC" %>


<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Request Involved Parties</h4>
<dx:ASPxGridView ID="grid" runat="server" KeyFieldName="Request_ID" Width="100%" OnDetailRowExpandedChanged="grid_DetailRowExpandedChanged1"
    ClientInstanceName="grid" AutoGenerateColumns="False" AutoPostBack="True"
    OnPageIndexChanging="grid_PageIndexChanging" Theme="Default" Font-Size="XX-Small">
    <Settings ShowGroupPanel="True" />
    <SettingsDataSecurity AllowInsert="False" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="False"></FilterControl>
    </SettingsPopup>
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
        <dx:GridViewToolbar Position="Top" ItemAlign="Left">
            <Items>
                <dx:GridViewToolbarItem Command="ShowCustomizationDialog" />
            </Items>
        </dx:GridViewToolbar>
    </Toolbars>
    <Columns>
        <dx:GridViewCommandColumn ShowDeleteButton="false" ShowEditButton="false" ShowNewButtonInHeader="false" VisibleIndex="0">
        </dx:GridViewCommandColumn>
        <dx:GridViewDataTextColumn FieldName="Request_ID" Caption="ID" VisibleIndex="1" ReadOnly="true" Visible="false" />

        <dx:GridViewDataTextColumn FieldName="RequestNO" Caption="Request No" SortOrder="Descending" />
                <dx:GridViewDataTextColumn FieldName="Requestedby" Caption="Requested By"></dx:GridViewDataTextColumn>

        <dx:GridViewDataTextColumn FieldName="RequestTypeName" Caption="Request Type" />
        <dx:GridViewDataTextColumn FieldName="RequestTitle" Caption="Request Title" />
        <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" />
        <dx:GridViewDataTextColumn FieldName="StateTxt" Caption="State" />
        <dx:GridViewDataTextColumn FieldName="PriorityTxt" Caption="Priority" />
        <dx:GridViewDataTextColumn FieldName="Createdby" Caption="Created by" />
        <dx:GridViewDataTextColumn FieldName="CreatedOn" Caption="Created On" ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Modifyby" Caption="Modify by" />
        <dx:GridViewDataTextColumn FieldName="ModifyOn" Caption="Modify On" ReadOnly="true">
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
    window.location.href = &quot;RDetails.aspx?ID=&quot; + key;
}
" />
    <SettingsCustomizationDialog Enabled="true" />
    <Settings ShowGroupPanel="True" ShowFooter="True" ShowFilterRow="false" />
    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
    <GroupSummary>
        <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
        <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
    </GroupSummary>
    <TotalSummary>
        <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
        <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
    </TotalSummary>
    <Templates>
        <DetailRow>

            <div style="width: 100%; height: 20px; background-color: darkgray; color: white">
                <label style="font-size: small; padding-left: 2%">Details</label>
            </div>
            <dx:ASPxGridView ID="RequestDetailGridView" runat="server" Width="100%" EnablePagingGestures="True" ClientInstanceName="RequestDetailGridView" AutoGenerateColumns="true"
                AutoPostBack="True"
                KeyFieldName="RequestDetail_ID" Font-Size="XX-Small" Theme="Default">
                <Columns>
                    <dx:GridViewDataTextColumn FieldName="RequestDetail_ID" Caption="RequestDetail_ID" ReadOnly="true" Visible="false" />
                    <dx:GridViewDataTextColumn FieldName="Request_ID" Caption="Request_ID" ReadOnly="true" Visible="false" />
                    <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" ReadOnly="true" />
                    <dx:GridViewDataTextColumn FieldName="Note" Caption="Note" ReadOnly="true" />
                    <dx:GridViewDataTextColumn FieldName="StateTxt" Caption="State" ReadOnly="true" />
                    <dx:GridViewDataCheckColumn FieldName="IsDone" Caption="Is Done">
                    </dx:GridViewDataCheckColumn>
                    <dx:GridViewDataTextColumn FieldName="Createdby" Caption="Created by" ReadOnly="true" />
                    <dx:GridViewDataTextColumn FieldName="CreatedOn" Caption="Created On" ReadOnly="true">
                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataColumn FieldName="Modifyby" Caption="Modify by" ReadOnly="true" />
                    <dx:GridViewDataTextColumn FieldName="ModifyOn" Caption="Modify On" ReadOnly="true">
                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                    </dx:GridViewDataTextColumn>
                </Columns>
            </dx:ASPxGridView>
        </DetailRow>
    </Templates>
    <SettingsDetail ShowDetailRow="true" AllowOnlyOneMasterRowExpanded="True" />
</dx:ASPxGridView>