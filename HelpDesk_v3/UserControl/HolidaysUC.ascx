<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="HolidaysUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.HolidaysUC" %>



<script src="../Content/js/sweetalert/JavaScript.js"></script>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Holidays</h4>
<div style="background-color: gainsboro; width: 100%">
           <dx:ASPxButton ID="bSave" runat="server" Text="Save" Width="60" Theme="Default" OnClick="bSave_Click" >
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
        <dx:TabPage Text=" New Holiday ">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl1" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="New Holiday" ColCount="4" GroupBoxDecoration="None" UseDefaultPaddings="false" >
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="HolidayDate" >
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                 <dx:ASPxDateEdit runat="server" ID="HolidayDate" DateOnError="Null" Font-Size="X-Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy">
                                                        <TimeSectionProperties Visible="false" />
                                                       <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                    </dx:ASPxDateEdit>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                    </dx:LayoutItem>


                                          <dx:LayoutItem Caption="Holiday Name :" >
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="HolidayNameTxt"  Font-Size="X-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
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


        <dx:TabPage Text="Holiday List">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl3" runat="server">
   <dx:ASPxGridView ID="GridView" runat="server" Theme="SoftOrange" Width="100%"
   KeyFieldName="HolidayDate" Font-Size="X-Small" AutoGenerateColumns="False"  OnRowDeleting="GridView_RowDeleting">
    <SettingsBehavior AutoExpandAllGroups="true" />

    <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Visible" VerticalScrollableHeight="450" />
    <Settings ShowFilterRow="false" ShowGroupPanel="True" ShowHeaderFilterButton="True" />

    <SettingsPager Mode="ShowPager" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="true"></FilterControl>
    </SettingsPopup>
    <SettingsPager PageSize="100" Mode="ShowPager" />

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
                        <dx:GridViewCommandColumn ShowNewButtonInHeader="false" ShowDeleteButton="true" ShowCancelButton="true" Width="100" />

        <dx:GridViewDataTextColumn FieldName="HolidayDate"  Caption="Holiday Date" ReadOnly="true"  Width="400" >
                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy" />
                    </dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="HolidayName" Caption="Holiday Name" Width="400"></dx:GridViewDataTextColumn>

        </Columns>

         <SettingsEditing Mode="Batch" />
    <SettingsCustomizationDialog Enabled="true" />
    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
  
</dx:ASPxGridView>

                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>
    </TabPages>
</dx:ASPxPageControl>