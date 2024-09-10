<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TicketListUserControl.ascx.cs" Inherits="HelpDesk_v1.UserControl.TicketListUserControl" %>


<<<<<<< HEAD
<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="Small" Theme="Default">
    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="Ticket List" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
            <Paddings PaddingTop="10px"></Paddings>

            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="16" />
=======

<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="XX-Small" Theme="Default">
    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="Ticket List" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                     <Paddings PaddingTop="0px"></Paddings>


            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="Small" />
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
<<<<<<< HEAD
                            <dx:ASPxGridView ID="GridView" runat="server" Theme="Metropolis" Width="100%"
                                KeyFieldName="Ticket_ID" Font-Size="X-Small" AutoGenerateColumns="False" OnHtmlRowPrepared="GridView_HtmlRowPrepared">
=======
                            <dx:ASPxGridView ID="GridView" runat="server" Theme="Office2010Silver" 
                                KeyFieldName="Ticket_Id" Font-Size="XX-Small" AutoGenerateColumns="False" OnHtmlRowPrepared="GridView_HtmlRowPrepared">
                                 <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Hidden" GridLines="Horizontal"  />
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                <Settings ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
                                <SettingsPopup>
                                    <FilterControl AutoUpdatePosition="False"></FilterControl>
                                </SettingsPopup>
                                <SettingsSearchPanel Visible="True" />
<<<<<<< HEAD
                                <Toolbars>
=======
                                  <Toolbars>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                    <dx:GridViewToolbar>
                                        <SettingsAdaptivity Enabled="true" EnableCollapseRootItemsToIcons="true" />
                                        <Items>
                                            <dx:GridViewToolbarItem Command="ExportToPdf" />
                                            <dx:GridViewToolbarItem Command="ExportToXls" />
                                            <dx:GridViewToolbarItem Command="ExportToDocx" />
<<<<<<< HEAD
                                        </Items>
                                    </dx:GridViewToolbar>
                                    <dx:GridViewToolbar Position="Top" ItemAlign="Left">
                                        <Items>
=======
                                            <dx:GridViewToolbarItem Command="Refresh" />
                                            <dx:GridViewToolbarItem Command="ClearFilter" />
                                            <dx:GridViewToolbarItem Command="ClearGrouping" />
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                            <dx:GridViewToolbarItem Command="ShowCustomizationDialog" />
                                        </Items>
                                    </dx:GridViewToolbar>
                                </Toolbars>
<<<<<<< HEAD
                                <Columns>

                                    <%--   <dx:GridViewCommandColumn ShowClearFilterButton="True" ShowDeleteButton="false" ShowEditButton="false" VisibleIndex="0">
                                        </dx:GridViewCommandColumn>
                                           <dx:GridViewDataColumn VisibleIndex="0" Caption="#">
                                            <DataItemTemplate>
                                            
                                            </DataItemTemplate>
                                        </dx:GridViewDataColumn>--%>
                                    <dx:GridViewDataTextColumn FieldName="Ticket_ID" VisibleIndex="1" Caption="Ticket_ID" ReadOnly="true" Visible="false"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Ticket_NO" VisibleIndex="2" Caption="Ticket_NO"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="BusinessUnit" VisibleIndex="4" Caption="Business Unit"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Department" VisibleIndex="5" Caption="Department"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="ToDepartment" VisibleIndex="6" Caption="To Department"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Priority" VisibleIndex="7" Caption="Priority"></dx:GridViewDataTextColumn>
                       <%--             <dx:GridViewDataTextColumn FieldName="Category" VisibleIndex="8" Caption="Category"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Subcategory" VisibleIndex="9" Caption="Subcategory"></dx:GridViewDataTextColumn>--%>
                                    <dx:GridViewDataTextColumn FieldName="State" VisibleIndex="10" Caption="State"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Subject" VisibleIndex="11" Caption="Subject"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="StartDate" VisibleIndex="12" Caption="Start Date">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn FieldName="DueDate" VisibleIndex="13" Caption="Due Date">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>

                                    <dx:GridViewDataTextColumn FieldName="TookTime" VisibleIndex="14" Caption="Took Time">
                                        <DataItemTemplate>
                                            <%# CalculateDaysDifference(Container.DataItem) %> 
                                        </DataItemTemplate>
                                    </dx:GridViewDataTextColumn>


                                    <dx:GridViewDataTextColumn FieldName="CreatedDate" VisibleIndex="15" Caption="Created Date" ReadOnly="true"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="ModifyDate" VisibleIndex="16" Caption="ModifyDate" ReadOnly="true"></dx:GridViewDataTextColumn>
=======
                                <Columns >
                                    <dx:GridViewDataTextColumn FieldName="Ticket_Id" VisibleIndex="1" Caption="Ticket_ID" ReadOnly="true" Visible="false"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Ticket_NO"  Caption="Ticket_NO" SortOrder="Descending"> </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="BTxt"   Caption="Business Unit"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="DeptTxt"  Caption="Department"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="ToDeptTxt"  Caption="To Department"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Requestedby"  Caption="Requested By"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="PriorityTxt"  Caption="Priority"></dx:GridViewDataTextColumn>
                                  <dx:GridViewDataTextColumn FieldName="CategoryName"  Caption="Category"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="SubCategoryName"  Caption="Subcategory"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="StateTxt"  Caption="State"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Subject"  Caption="Subject"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="StartDate"  Caption="Start Date">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="DueDate"  Caption="Due Date">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                   <%--                 <dx:GridViewDataTextColumn FieldName="TookTime"  Caption="Took Time">
                                        <DataItemTemplate>
                                            <%# CalculateDaysDifference(Container.DataItem) %> 
                                        </DataItemTemplate>
                                    </dx:GridViewDataTextColumn>--%>
                                         <dx:GridViewDataTextColumn FieldName="Createdby"  Caption="CreatedBy" ReadOnly="true"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="CreatedOn"  Caption="Created Date" ReadOnly="true">
                                           <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Modifyby"  Caption="ModifyBy" ReadOnly="true"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="ModifyOn"  Caption="ModifyDate" ReadOnly="true">
                                           <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                     <dx:GridViewDataTextColumn FieldName="AssignedUsersDisplay"  Caption="Assigned To"></dx:GridViewDataTextColumn>
>>>>>>> 1685cb1ead13f68a88db1977af778fbc9c58aff1
                                  </Columns>
                                  <ClientSideEvents RowDblClick="function OnRowDoubleClick(s, e) {
                                  var visibleIndex = e.visibleIndex;
                                  var key = s.GetRowKey(visibleIndex);
                                  window.location.href = &quot;TicketDetails.aspx?ID=&quot; + key;
                                                          }" />
                                <SettingsCustomizationDialog Enabled="true" />
                                <Settings ShowGroupPanel="True" ShowFooter="True" ShowFilterRow="True" />
                                <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
                                <GroupSummary>
                                    <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
                                    <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
                                </GroupSummary>
                                <TotalSummary>
                                    <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
                                    <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
                                </TotalSummary>
                            </dx:ASPxGridView>

                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>


            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>
