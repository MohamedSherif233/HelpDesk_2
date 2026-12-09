<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CategoriesListUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.CategoriesListUC" %>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Category List</h4>

<dx:ASPxGridView ID="GridView" runat="server" Theme="SoftOrange"
    Font-Size="X-Small" Font-Bold="true" AutoGenerateColumns="False" Width="100%">
    <Settings VerticalScrollBarMode="Auto" />
    <SettingsBehavior AutoExpandAllGroups="true" />
    <Settings ShowGroupPanel="True" />
    <SettingsSearchPanel Visible="True" />

    <Settings VerticalScrollableHeight="450" />
    <SettingsPager PageSize="50" />

    <Columns>

        <dx:GridViewDataTextColumn FieldName="CategoryId" Caption="CategoryId" Visible="false"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="CategoryName" Caption="Category" SortOrder="Descending" GroupIndex="0"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="SubCategoryId " Caption="SubCategoryId" Visible="false"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="SubCategoryName" Caption="Subcategory"></dx:GridViewDataTextColumn>
    </Columns>
    <GroupSummary>
        <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
        <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
    </GroupSummary>
</dx:ASPxGridView>