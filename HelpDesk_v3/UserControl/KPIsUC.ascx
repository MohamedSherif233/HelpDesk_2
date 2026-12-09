<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="KPIsUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.KPIsUC" %>

<script src="../Content/js/sweetalert/JavaScript.js"></script>



<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">KPI </h4>


  <dx:ASPxButton ID="bNewKPI_Popup" runat="server" Text="KPI" Font-Size="Small" Width="60" Theme="Default" OnClick="bNewKPI_Popup_Click">
    <Image IconID="iconbuilder_actions_add_svg_16x16">
    </Image>
</dx:ASPxButton>





<br />

 <dx:ASPxGridView ID="GridKPIsDetails" runat="server" Width="100%" 
                Theme="SoftOrange" Font-Size="X-Small"
                AutoGenerateColumns="False"
                KeyFieldName="ID"
                OnRowDeleting="GridKPIsDetails_RowDeleting"  OnRowUpdating="GridKPIsDetails_RowUpdating">
             <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Visible" VerticalScrollableHeight="400" />

    <Settings ShowFilterRow="false" ShowGroupPanel="true" ShowHeaderFilterButton="True" />
    <SettingsPager Mode="ShowPager" />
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
                <Settings ShowFooter="true" />
               <Settings ShowGroupFooter="VisibleIfExpanded" />

                <Columns>
                    <dx:GridViewCommandColumn ShowNewButtonInHeader="false" ShowDeleteButton="true" ShowCancelButton="true" Width="50" />
                  
                    <dx:GridViewDataComboBoxColumn FieldName="ID" Caption="ID" Visible="false">
                    </dx:GridViewDataComboBoxColumn>   

                    <dx:GridViewDataComboBoxColumn FieldName="Year" Caption="Year"  GroupIndex="0">
                    </dx:GridViewDataComboBoxColumn>

                    <dx:GridViewDataComboBoxColumn FieldName="Quarter" Caption="Quarter" GroupIndex="1">
    <PropertiesComboBox>
        <Items>
            <dx:ListEditItem Value="Q1" Text="Q1" />
            <dx:ListEditItem Value="Q2" Text="Q2" />
            <dx:ListEditItem Value="Q3" Text="Q3" />
            <dx:ListEditItem Value="Q4" Text="Q4" />
        </Items>
    </PropertiesComboBox>
</dx:GridViewDataComboBoxColumn>

                    
                    <dx:GridViewDataComboBoxColumn FieldName="DepartmentName" Caption="Department" Width="150" >
                    </dx:GridViewDataComboBoxColumn>  
                    <dx:GridViewDataComboBoxColumn FieldName="KPI_Name" Caption="KPI" Width="280" >
                    </dx:GridViewDataComboBoxColumn>


                    <dx:GridViewDataTextColumn FieldName="KPIsTarget" Caption="KPI Target"   ReadOnly="true">
                          <PropertiesTextEdit DisplayFormatString="{0} %" />
                        </dx:GridViewDataTextColumn>

                    <dx:GridViewDataMemoColumn FieldName="Formulas" Caption="Formulas" Width="280" >
                    </dx:GridViewDataMemoColumn>

                    <dx:GridViewDataTextColumn FieldName="Weight" Caption="KPI Weight"  ReadOnly="true"  >
                        <PropertiesTextEdit DisplayFormatString="{0} %"   />
                        
                    </dx:GridViewDataTextColumn>

                    <dx:GridViewDataTextColumn FieldName="Results" Caption="Result" Width="280" >
                    </dx:GridViewDataTextColumn>

                   <dx:GridViewDataComboBoxColumn FieldName="Achieved" Caption="Achieved (0%-100%)" Width="150">
                        <PropertiesComboBox>
                            <Items>
                                <dx:ListEditItem Text="1%" Value="1" />
                                <dx:ListEditItem Text="2%" Value="2" />
                                <dx:ListEditItem Text="3%" Value="3" />
                                <dx:ListEditItem Text="4%" Value="4" />
                                <dx:ListEditItem Text="5%" Value="5" />
                                <dx:ListEditItem Text="6%" Value="6" />
                                <dx:ListEditItem Text="7%" Value="7" />
                                <dx:ListEditItem Text="8%" Value="8" />
                                <dx:ListEditItem Text="9%" Value="9" />
                                <dx:ListEditItem Text="10%" Value="10" />
                                <dx:ListEditItem Text="15%" Value="15" />
                                <dx:ListEditItem Text="20%" Value="20" />
                                <dx:ListEditItem Text="25%" Value="25" />
                                <dx:ListEditItem Text="30%" Value="30" />
                                <dx:ListEditItem Text="35%" Value="35" />
                                <dx:ListEditItem Text="40%" Value="40" />
                                <dx:ListEditItem Text="45%" Value="45" />
                                <dx:ListEditItem Text="50%" Value="50" />
                                <dx:ListEditItem Text="55%" Value="55" />
                                <dx:ListEditItem Text="60%" Value="60" />
                                <dx:ListEditItem Text="65%" Value="65" />
                                <dx:ListEditItem Text="70%" Value="70" />
                                <dx:ListEditItem Text="75%" Value="75" />
                                <dx:ListEditItem Text="80%" Value="80" />
                                <dx:ListEditItem Text="85%" Value="85" />
                                <dx:ListEditItem Text="90%" Value="90" />
                                <dx:ListEditItem Text="95%" Value="95" />
                                <dx:ListEditItem Text="100%" Value="100" />
                            </Items>
                        </PropertiesComboBox>
                    </dx:GridViewDataComboBoxColumn>
                    <dx:GridViewDataTextColumn FieldName="KPIDepartmentPercentage" Caption="KPI Dep Percentage %"
                      ReadOnly="true" Width="150">

                        <PropertiesTextEdit DisplayFormatString="{0} %" />

                    </dx:GridViewDataTextColumn>

                </Columns>
     
    <GroupSummary>
        <dx:ASPxSummaryItem FieldName="Weight" SummaryType="Sum" DisplayFormat=" {0} %"   ShowInGroupFooterColumn="Weight"/>
        <dx:ASPxSummaryItem FieldName="KPIDepartmentPercentage" SummaryType="Sum" DisplayFormat="{0} %"  ShowInGroupFooterColumn="KPIDepartmentPercentage"/>
    </GroupSummary>
                <SettingsEditing Mode="Batch" />
                <SettingsCustomizationDialog Enabled="true" />
                <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
            </dx:ASPxGridView>


<dx:ASPxPopupControl ID="PopupControl" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="New KPIs"
    CloseOnEscape="false" CloseAction="CloseButton" ShowFooter="false" Font-Size="Small" Theme="Default">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="0%">
        <Paddings Padding="0px" PaddingTop="10px" PaddingLeft="0%" PaddingBottom="0px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowTop" HorizontalAlign="WindowCenter" MaxWidth="100%"  />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxFormLayout runat="server" ID="FormLayout1" CssClass="formLayout" Font-Size="X-Small" Font-Bold="true" Theme="Default" BackColor="White" Width="100%">

                <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                <Items>
                    <dx:LayoutGroup Caption="" ColCount="4" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                        <Paddings PaddingTop="0px"></Paddings>
                        <GroupBoxStyle>
                            <Caption Font-Bold="true" Font-Size="x-Small" />
                        </GroupBoxStyle>
                        <Items>
                            <dx:LayoutItem Caption="Department" Paddings-PaddingTop="0px">
                                <LayoutItemNestedControlCollection>
                                    <dx:LayoutItemNestedControlContainer>
                                        <dx:ASPxComboBox ID="DepartmentLst" runat="server" Font-Size="X-Small">
                                            <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                <RequiredField IsRequired="True"></RequiredField>
                                            </ValidationSettings>
                                        </dx:ASPxComboBox>
                                    </dx:LayoutItemNestedControlContainer>
                                </LayoutItemNestedControlCollection>
                            </dx:LayoutItem>
                            <dx:LayoutItem Caption="Quarter" Paddings-PaddingTop="0px">
                                <LayoutItemNestedControlCollection>
                                    <dx:LayoutItemNestedControlContainer>
                                        <dx:ASPxComboBox ID="QuarterLst" runat="server" Font-Size="X-Small">
                                            <Items>
                                                <dx:ListEditItem Value="Q1" Text="Q1" />
                                                <dx:ListEditItem Value="Q2" Text="Q2" />
                                                <dx:ListEditItem Value="Q3" Text="Q3" />
                                                <dx:ListEditItem Value="Q4" Text="Q4" />
                                            </Items>
                                            <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                <RequiredField IsRequired="True"></RequiredField>
                                            </ValidationSettings>
                                        </dx:ASPxComboBox>
                                    </dx:LayoutItemNestedControlContainer>
                                </LayoutItemNestedControlCollection>
                            </dx:LayoutItem>
                            <dx:LayoutItem Caption="Year" Paddings-PaddingTop="0px">
                                <LayoutItemNestedControlCollection>
                                    <dx:LayoutItemNestedControlContainer>
                                        <dx:ASPxComboBox ID="YearsLst" runat="server" Font-Size="X-Small">
                                            <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                <RequiredField IsRequired="True"></RequiredField>
                                            </ValidationSettings>
                                        </dx:ASPxComboBox>
                                    </dx:LayoutItemNestedControlContainer>
                                </LayoutItemNestedControlCollection>
                            </dx:LayoutItem>
                        </Items>
                    </dx:LayoutGroup>
                </Items>
            </dx:ASPxFormLayout>
            <br />
            <dx:ASPxGridView ID="GridKPIs" runat="server" Width="100%" 
                Theme="SoftOrange" Font-Size="Small"
                AutoGenerateColumns="False"
                KeyFieldName="ID"

                OnRowInserting="GridKPIs_RowInserting">
                <Settings ShowFooter="true" />
                <Columns>
                    <dx:GridViewCommandColumn ShowNewButtonInHeader="true" ShowDeleteButton="true" ShowCancelButton="true" Width="150"  />
                 
                      <dx:GridViewDataComboBoxColumn FieldName="ID" Caption="ID" Visible="false">
                    </dx:GridViewDataComboBoxColumn>   
                    <dx:GridViewDataComboBoxColumn FieldName="KPI_Name" Caption="KPIs" Width="300px">
                    </dx:GridViewDataComboBoxColumn>
                    <dx:GridViewDataMemoColumn FieldName="Formulas" Caption="Formulas" Width="600">
                    </dx:GridViewDataMemoColumn> 
                    <dx:GridViewDataTextColumn FieldName="Results" Caption="Results" Width="300">
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataComboBoxColumn FieldName="Achieved" Caption="Achieved (0%-100%)" Width="100">
                        <PropertiesComboBox>
                            <Items>
                                <dx:ListEditItem Text="1%" Value="1" />
                                <dx:ListEditItem Text="2%" Value="2" />
                                <dx:ListEditItem Text="3%" Value="3" />
                                <dx:ListEditItem Text="4%" Value="4" />
                                <dx:ListEditItem Text="5%" Value="5" />
                                <dx:ListEditItem Text="6%" Value="6" />
                                <dx:ListEditItem Text="7%" Value="7" />
                                <dx:ListEditItem Text="8%" Value="8" />
                                <dx:ListEditItem Text="9%" Value="9" />
                                <dx:ListEditItem Text="10%" Value="10" />
                                <dx:ListEditItem Text="15%" Value="15" />
                                <dx:ListEditItem Text="20%" Value="20" />
                                <dx:ListEditItem Text="25%" Value="25" />
                                <dx:ListEditItem Text="30%" Value="30" />
                                <dx:ListEditItem Text="35%" Value="35" />
                                <dx:ListEditItem Text="40%" Value="40" />
                                <dx:ListEditItem Text="45%" Value="45" />
                                <dx:ListEditItem Text="50%" Value="50" />
                                <dx:ListEditItem Text="55%" Value="55" />
                                <dx:ListEditItem Text="60%" Value="60" />
                                <dx:ListEditItem Text="65%" Value="65" />
                                <dx:ListEditItem Text="70%" Value="70" />
                                <dx:ListEditItem Text="75%" Value="75" />
                                <dx:ListEditItem Text="80%" Value="80" />
                                <dx:ListEditItem Text="85%" Value="85" />
                                <dx:ListEditItem Text="90%" Value="90" />
                                <dx:ListEditItem Text="95%" Value="95" />
                                <dx:ListEditItem Text="100%" Value="100" />
                            </Items>
                        </PropertiesComboBox>
                    </dx:GridViewDataComboBoxColumn>
                </Columns>
                <Settings VerticalScrollableHeight="594" />
                <SettingsEditing Mode="Batch" />
            </dx:ASPxGridView>
        </dx:PopupControlContentControl>
    </ContentCollection>
    <FooterTemplate>

    </FooterTemplate>
</dx:ASPxPopupControl>

