<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="TicketsResolutionPerformanceUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.TicketsResolutionPerformanceUC" %>
<script src="../Content/js/sweetalert/JavaScript.js"></script>

<h4 style="margin: 0%; padding: 0%; background-color: gainsboro">Tickets Resolution Performance</h4>
<hr style="background-color: orangered; color: orangered; height: 3px" ; margin:0% ; padding:0%" />
<style>
    .msg-box {
    display: block;
    margin: 15px auto;
    padding: 12px 20px;
    width: 85%;
    border-radius: 6px;
    text-align: center;
    font-size: 13px;
    box-shadow: 0 4px 10px rgba(0,0,0,0.1);
}

.msg-info {
    background-color: #e7f3fe;
    color: #0c5460;
    border: 1px solid #b8daff;
}



</style>
<dx:ASPxFormLayout runat="server" ID="FormLayout1" CssClass="formLayout" Font-Size="X-Small" Theme="Metropolis" Font-Bold="true" >
    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
    <Items>
        <dx:LayoutGroup Caption="" ColCount="4" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
            <Paddings ></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" Font-Size="Small" />
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="Years" Paddings-PaddingTop="0px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxComboBox ID="YearsLst" runat="server"  AutoPostBack="True" Font-Size="X-Small" Font-Bold="true"
                                OnSelectedIndexChanged="YearsLst_SelectedIndexChanged">
                                          <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                            </dx:ASPxComboBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>

                </dx:LayoutItem>

                <dx:LayoutItem Caption="Quarters" Paddings-PaddingTop="0px">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxComboBox ID="QuartersLst" runat="server" Font-Size="X-Small" Font-Bold="true">
                                          <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                        <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                            </dx:ASPxComboBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>

                </dx:LayoutItem>

                     <dx:LayoutItem Caption="" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                               <dx:ASPxButton ID="bGenerateReport" runat="server" Font-Size="X-Small" Text="Generate" Width="80" Theme="Default" OnClick="bGenerateReport_Click">
                                            <Image IconID="snap_datasource_svg_16x16">
                                            </Image>
                                        </dx:ASPxButton>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>

                          <dx:LayoutItem Caption="" >
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                             <dx:ASPxTextBox runat="server" ID="CompletionPercentageTxt"  Font-Size="Small" Font-Bold="true" ReadOnly="true" Border-BorderStyle="None" ForeColor="OrangeRed"  >
                                 
                                </dx:ASPxTextBox>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>

            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>
    <dx:ASPxLabel ID="MessageTxt" runat="server"
    CssClass="msg-box msg-info"
    Font-Size="Small"
    Font-Bold="true" Text="Note: Solving_Days are calculated by excluding Fridays, Saturdays, and official holidays recorded in the Holidays table.">
</dx:ASPxLabel>
<dx:ASPxGridView ID="GridView" runat="server" Theme="SoftOrange" Width="100%" EnableCallbacks="True" 
    KeyFieldName="Ticket_Id" Font-Size="X-Small" AutoGenerateColumns="False"    OnPageIndexChanged="GridView_PageIndexChanged"    
    OnHtmlDataCellPrepared="GridView_HtmlDataCellPrepared"  OnCustomUnboundColumnData="GridView_CustomUnboundColumnData">

    <SettingsBehavior AutoExpandAllGroups="true" />
    <Settings ShowFilterRow="false" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
    <SettingsPager Mode="ShowPager" />
    <Settings ShowFooter="True" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="true"></FilterControl>

    </SettingsPopup>

<SettingsPager PageSize="30" Mode="ShowPager" />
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
        <dx:GridViewDataTextColumn FieldName="ID" Caption="ID" ReadOnly="true" Visible="false" ></dx:GridViewDataTextColumn>
           <dx:GridViewDataTextColumn FieldName="Ticket_Id" Caption="Ticket_Id"  ReadOnly="true" Visible="false" >
           </dx:GridViewDataTextColumn>
          <dx:GridViewDataTextColumn FieldName="Ticket_NO" Caption="Ticket Number" SortOrder="Descending">
          </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="StartDate" Caption="Start Date"  ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy " />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="DueDate" Caption="Due Date"  ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy " />
        </dx:GridViewDataTextColumn>
         <dx:GridViewDataTextColumn FieldName="Solving_Days" Caption="Solving Days" ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="0" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="More_Than_5_Days" Caption="More Than 5 Days" ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="0" />
        </dx:GridViewDataTextColumn>
          <dx:GridViewDataTextColumn FieldName="Year" Caption="Year"  ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="0" />
        </dx:GridViewDataTextColumn>
         <dx:GridViewDataTextColumn FieldName="Quarter" Caption="Quarter"  ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="0" />
        </dx:GridViewDataTextColumn>

       <dx:GridViewDataTextColumn Caption="Completion Percentage %" UnboundType="Integer" FieldName="CompletionPercentage" Visible="true"  >
 <PropertiesTextEdit DisplayFormatString="0 '%'"  />

       </dx:GridViewDataTextColumn>


    </Columns>
       <ClientSideEvents RowDblClick="function OnRowDoubleClick(s, e) {
                                  var visibleIndex = e.visibleIndex;
                                  var key = s.GetRowKey(visibleIndex);
                                  window.location.href = &quot;TkDetails.aspx?ID=&quot; + key;
                                                          }" />

    <TotalSummary>
        <dx:ASPxSummaryItem FieldName="Solving_Days" SummaryType="Count" ShowInColumn="Solving_Days" DisplayFormat="0" />
        <dx:ASPxSummaryItem FieldName="More_Than_5_Days" SummaryType="Sum" ShowInColumn="More_Than_5_Days" DisplayFormat="0" />
    </TotalSummary>
      <TotalSummary>
        <dx:ASPxSummaryItem FieldName="CompletionPercentage" SummaryType="Custom" ShowInColumn="" DisplayFormat="Completion Percentage: {0}%" />
    </TotalSummary>
      <SettingsCustomizationDialog Enabled="true" />
    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
</dx:ASPxGridView>


  

<dx:ASPxPopupControl ID="PopupControl1" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Confirmation Message" CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="12">
        <Paddings Padding="0px" PaddingTop="12px" PaddingLeft="20%" PaddingBottom="12px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowCenter" MaxWidth="30%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxLabel ID="ASPxLabel1" runat="server" Font-Size="Small" Font-Bold="true"
                Text="Are You Want To Generate The Report Data ? " Border-BorderStyle="None">
            </dx:ASPxLabel>
        </dx:PopupControlContentControl>
    </ContentCollection>

    <FooterTemplate>
        <dx:ASPxFormLayout runat="server" ID="footerFormLayout" Width="100%" CssClass="clearPaddings">
            <Styles LayoutItem-CssClass="clearPaddings" LayoutGroup-CssClass="clearPaddings" />
            <Items>
                <dx:LayoutGroup GroupBoxDecoration="None">
                    <Paddings Padding="0" />
                    <Items>
                        <dx:LayoutItem ShowCaption="False">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <div class="buttonsContainer">
                                        <dx:ASPxButton ID="bGenerateReportCancelPopup" runat="server" CssClass="cancelButton" Text="Close" AutoPostBack="false" Width="80"
                                            Theme="Metropolis" Font-Size="X-Small" OnClick="bGenerateReportCancelPopup_Click">
                                            <ClientSideEvents Click="function(s, e) { modal1.Hide(); }" />
                                            <Image IconID="actions_cancel_16x16"></Image>
                                        </dx:ASPxButton>
                                     
                                    </div>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
    </FooterTemplate>
</dx:ASPxPopupControl>