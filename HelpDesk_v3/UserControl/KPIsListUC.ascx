<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="KPIsListUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.KPIsListUC" %>

<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">All KPI</h4>
<script src="../Content/js/sweetalert/JavaScript.js"></script>



<div style="background-color: gainsboro; width: 100%">
                           <dx:ASPxButton ID="bSave" runat="server" Text="Save" Font-Size="Small" Width="60" Theme="Default" OnClick="bSave_Click">
                                    <Image IconID="save_saveall_16x16">
                                    </Image>
                                </dx:ASPxButton>

    
               <dx:ASPxButton ID="bNew" runat="server" Text="New"  Font-Size="Small" Width="60" Theme="Default"  OnClick="bNew_Click">
                   <Image IconID="tasks_newtask_16x16">
                   </Image>
                   </dx:ASPxButton>
</div>
<dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" Height="350px"
    CssClass="dxtcFixed dxtcAligned horizontal-center-aligned" TabAlign="Justify" ActiveTabIndex="0" EnableTabScrolling="True" Theme="Default">
    <TabStyle Paddings-PaddingLeft="50px" Paddings-PaddingRight="50px">
        <Paddings PaddingLeft="50px" PaddingRight="50px"></Paddings>
    </TabStyle>
    <ContentStyle>
        <Paddings PaddingLeft="20px" />
    </ContentStyle>

    <TabPages>
        <dx:TabPage Text="New KPI">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl1" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="X-Small" Font-Bold="true" Theme="Default" BackColor="White" Width="100%">

                <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                <Items>
                    <dx:LayoutGroup Caption="New KPI" ColCount="1" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                        <Paddings PaddingTop="0px"></Paddings>
                        <GroupBoxStyle>
                            <Caption Font-Bold="true" Font-Size="x-Small" />
                        </GroupBoxStyle>
                        <Items>
                            <dx:LayoutItem Caption="KPI"  Width="500">
                                <LayoutItemNestedControlCollection>
                                    <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="KPITxt"   Font-Size="X-Small" >
                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                    <RequiredField IsRequired="True"></RequiredField>
                                    </ValidationSettings>
                                    </dx:ASPxTextBox>
                                    </dx:LayoutItemNestedControlContainer>
                                </LayoutItemNestedControlCollection>
                            </dx:LayoutItem>

                                    <dx:LayoutItem Caption="Target" Paddings-PaddingTop="0px" Width="500">
                                <LayoutItemNestedControlCollection>
                                    <dx:LayoutItemNestedControlContainer>
                                  <dx:ASPxTextBox runat="server" ID="TargetTxt"   Font-Size="X-Small" >
                                          <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                    </dx:LayoutItemNestedControlContainer>
                                </LayoutItemNestedControlCollection>
                            </dx:LayoutItem>
                            <dx:LayoutItem Caption="Weight" Width="500">
                                <LayoutItemNestedControlCollection>
                                    <dx:LayoutItemNestedControlContainer>
                                       <dx:ASPxTextBox runat="server" ID="WeightTxt" Font-Size="X-Small" >
                                               <MaskSettings Mask="########" AllowMouseWheel="false" />
                                               <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                    </dx:ASPxTextBox>
                                    </dx:LayoutItemNestedControlContainer>
                                </LayoutItemNestedControlCollection>
                            </dx:LayoutItem>
                            
                            <dx:LayoutItem Caption="" Paddings-PaddingTop="0px">
                                <LayoutItemNestedControlCollection>
                                    <dx:LayoutItemNestedControlContainer>
              
                                    </dx:LayoutItemNestedControlContainer>
                                </LayoutItemNestedControlCollection>
                            </dx:LayoutItem>

                                
                        </Items>
                    </dx:LayoutGroup>
                </Items>
            </dx:ASPxFormLayout>
                  


                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>


        <dx:TabPage Text="KPI List">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl3" runat="server">
                     <dx:ASPxGridView ID="GridKPIsDetails" runat="server" Width="100%" 
                Theme="SoftOrange" Font-Size="X-Small"
                AutoGenerateColumns="False" KeyFieldName="KPI_ID" >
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
               

                <Columns>
                    <dx:GridViewDataTextColumn FieldName="KPI_ID" Caption="KPI_ID" Visible="false" >
                    </dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="KPI_Name" Caption="KPI" Width="600"  >
                    </dx:GridViewDataTextColumn>


                    <dx:GridViewDataTextColumn FieldName="Target" Caption="KPI Target" Width="200" >
                          <PropertiesTextEdit DisplayFormatString="{0} %" />
                        </dx:GridViewDataTextColumn>

                    <dx:GridViewDataTextColumn FieldName="Weight" Caption="KPI Weight"  Width="200"  >
                        <PropertiesTextEdit DisplayFormatString="{0} %"   />
                    </dx:GridViewDataTextColumn>
                </Columns>
<%--                <SettingsEditing Mode="Batch" />--%>
                <SettingsCustomizationDialog Enabled="true" />
                <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
            </dx:ASPxGridView>

                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>

               



    </TabPages>
</dx:ASPxPageControl>
