<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="WHBTR_ReportUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.WHBTR_ReportUC" %>

<script src="../Content/js/sweetalert/JavaScript.js"></script>

<h4 style="margin: 0%; padding: 0%; background-color: gainsboro">Work Hour-Based Ticket Resolution Report</h4>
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
                            <dx:ASPxComboBox ID="YearsLst" runat="server" AutoPostBack="True" Font-Size="X-Small" Font-Bold="true">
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
    KeyFieldName="Ticket_Id" Font-Size="X-Small" AutoGenerateColumns="False"   
   >

    <SettingsBehavior AutoExpandAllGroups="true" />
    <Settings ShowFilterRow="false" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
    <SettingsPager Mode="ShowPager" />
    <Settings ShowFooter="True" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="true"></FilterControl>

    </SettingsPopup>

<SettingsPager PageSize="20" Mode="ShowPager" />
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
           

           <dx:GridViewDataTextColumn FieldName="Ticket_Id" Caption="Ticket_Id"  ReadOnly="true" Visible="false" >
           </dx:GridViewDataTextColumn>
          <dx:GridViewDataTextColumn FieldName="Ticket_NO" Caption="Ticket Number" SortOrder="Descending">
          </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="StartDate" Caption="Start Date"  ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="DueDate" Caption="Due Date"  ReadOnly="true">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
     
        
          <dx:GridViewDataTextColumn FieldName="YearValue" Caption="Year"  ReadOnly="true">
        </dx:GridViewDataTextColumn>

           <dx:GridViewDataTextColumn FieldName="QuarterValue" Caption="Quarter"  ReadOnly="true">
        </dx:GridViewDataTextColumn>
         <dx:GridViewBandColumn Caption="Ticket resolution time is fixed based on Issue Type">
    <Columns>
               <dx:GridViewDataTextColumn FieldName="IssueTypeName" Caption="IssueType" ReadOnly="true">
        </dx:GridViewDataTextColumn>

        <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" ReadOnly="true">
        </dx:GridViewDataTextColumn>

        <dx:GridViewDataTextColumn FieldName="Days" Caption="Days" ReadOnly="true">
        </dx:GridViewDataTextColumn>

                <dx:GridViewDataTextColumn FieldName="Hours" Caption="Hours" ReadOnly="true">
        </dx:GridViewDataTextColumn>

                <dx:GridViewDataTextColumn FieldName="Minutes" Caption="Minutes" ReadOnly="true">
     
        </dx:GridViewDataTextColumn>
            </Columns>
</dx:GridViewBandColumn>



            <dx:GridViewDataTextColumn FieldName="Solving_Days" Caption="Solving Days" ReadOnly="true">
        </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Solving_Hours" Caption="Solving_Hours" ReadOnly="true">
        </dx:GridViewDataTextColumn>
            <dx:GridViewDataTextColumn FieldName="Solving_Minutes" Caption="Solving_Minutes" ReadOnly="true">
        </dx:GridViewDataTextColumn>

    </Columns>
       <ClientSideEvents RowDblClick="function OnRowDoubleClick(s, e) {
                                  var visibleIndex = e.visibleIndex;
                                  var key = s.GetRowKey(visibleIndex);
                                  window.location.href = &quot;TkDetails.aspx?ID=&quot; + key;
                                                          }" />

      <SettingsCustomizationDialog Enabled="true" />
    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
</dx:ASPxGridView>
