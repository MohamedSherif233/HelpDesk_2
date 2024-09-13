<%@ Page Title="" Language="C#" MasterPageFile="~/HD.Master" AutoEventWireup="true" CodeBehind="TicketList_API.aspx.cs" Inherits="HelpDesk_v1.TicketList_API" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    		         <dx:ASPxGridView ID="GridView"  runat="server" AutoGenerateColumns="true"
                                Theme="Metropolis" Width="100%" 
                               Font-Size="X-Small" EnableTheming="True" AutoPostBack="True">
                                <Settings ShowGroupPanel="True" ShowFooter="True" ShowFilterRow="True" />
                                <Settings ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                <SettingsDataSecurity AllowInsert="False" />
                                <SettingsPopup>
                                    <FilterControl AutoUpdatePosition="False"></FilterControl>
                                </SettingsPopup>
                                <SettingsSearchPanel Visible="True" />
                                <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
                                <Columns>
                                 
                                </Columns>
                                <SettingsCustomizationDialog Enabled="true" />
                                <Toolbars>
                                    <dx:GridViewToolbar>
                                        <SettingsAdaptivity Enabled="true" EnableCollapseRootItemsToIcons="true" />
                                        <Items>
                                            <dx:GridViewToolbarItem Command="ExportToPdf" />
                                            <dx:GridViewToolbarItem Command="ExportToXls" />
                                            <dx:GridViewToolbarItem Command="ExportToDocx" />
                                        </Items>
                                    </dx:GridViewToolbar>
                                    <dx:GridViewToolbar Position="Top" ItemAlign="Left">
                                        <Items>
                                            <dx:GridViewToolbarItem Command="ShowCustomizationDialog" />
                                        </Items>
                                    </dx:GridViewToolbar>
                                </Toolbars>
                                <TotalSummary>
                                    <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
                                    <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
                                </TotalSummary>
                                <GroupSummary>
                                    <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
                                    <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
                                </GroupSummary>
                            </dx:ASPxGridView>


</asp:Content>
