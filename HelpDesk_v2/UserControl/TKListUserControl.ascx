<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TKListUserControl.ascx.cs" Inherits="HelpDesk_v1.UserControl.TKListUserControl" %>




<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="XX-Small"  Theme="Default" Width="100%"  Height="100%">
    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700"  />
    <Items>
        <dx:LayoutGroup Caption="Ticket List" ColCount="1"  GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings PaddingTop="0px"></Paddings>
           
            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="Small"   />
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxGridView ID="GridView" runat="server" Theme="Office2010Silver" 
                                KeyFieldName="Ticket_Id" Font-Size="XX-Small" AutoGenerateColumns="False" OnHtmlRowPrepared="GridView_HtmlRowPrepared"  >
                                 <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Hidden" GridLines="Horizontal"  />
                                <Settings ShowFilterRow="True" ShowGroupPanel="True" ShowHeaderFilterButton="True"  />
                                <SettingsPopup>
                                    <FilterControl AutoUpdatePosition="False"></FilterControl>
                                </SettingsPopup>
                                <SettingsSearchPanel Visible="True" />
                              <Toolbars>
                                    <dx:GridViewToolbar>
                                        <SettingsAdaptivity Enabled="true" EnableCollapseRootItemsToIcons="true" />
                                        <Items>
                                            <dx:GridViewToolbarItem Command="ExportToPdf" />
                                            <dx:GridViewToolbarItem Command="ExportToXls" />
                                            <dx:GridViewToolbarItem Command="ExportToDocx" />
                                            <dx:GridViewToolbarItem Command="Refresh" />
                                            <dx:GridViewToolbarItem Command="ClearFilter" />
                                            <dx:GridViewToolbarItem Command="ClearGrouping" />
                                            <dx:GridViewToolbarItem Command="ShowCustomizationDialog" />
                                        </Items>
                                    </dx:GridViewToolbar>
                                </Toolbars>
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="Ticket_Id" VisibleIndex="1" Caption="Ticket_ID" ReadOnly="true" Visible="false"  ></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Ticket_NO"  Caption="Ticket_NO" SortOrder="Descending"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="BTxt"  Caption="Business Unit"></dx:GridViewDataTextColumn>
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

<%--                                    <dx:GridViewDataTextColumn FieldName="TookTime"  Caption="Took Time">
                                        <DataItemTemplate>
                                            <%# CalculateDaysDifference(Container.DataItem) %> 
                                        </DataItemTemplate>
                                    </dx:GridViewDataTextColumn>--%>
                                         <dx:GridViewDataTextColumn FieldName="Createdby"  Caption="CreatedBy" ReadOnly="true"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="CreatedOn"  Caption="Created Date" ReadOnly="true">
                                          <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Modifyby"  Caption="ModifyBy" ReadOnly="true">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="ModifyOn"  Caption="ModifyDate" ReadOnly="true">
                                     <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Approvedby"  Caption="Approved by" ReadOnly="true"></dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="ApprovedOn"  Caption="Approved On" ReadOnly="true">
                                    <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>

                                      <dx:GridViewDataTextColumn FieldName="AssignedUsersDisplay"  Caption="Assigned To"></dx:GridViewDataTextColumn>

                                  </Columns>

                                  <ClientSideEvents RowDblClick="function OnRowDoubleClick(s, e) {
                                  var visibleIndex = e.visibleIndex;
                                  var key = s.GetRowKey(visibleIndex);
                                  window.location.href = &quot;TkDetails.aspx?ID=&quot; + key;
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
