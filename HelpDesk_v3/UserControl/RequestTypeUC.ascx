<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="RequestTypeUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.RequestTypeUC" %>


<script src="../Content/js/sweetalert/JavaScript.js"></script>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Request Type</h4>

<dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" Height="350px"
    CssClass="dxtcFixed dxtcAligned horizontal-center-aligned" TabAlign="Justify" ActiveTabIndex="0" EnableTabScrolling="True" Theme="Default">
    <TabStyle Paddings-PaddingLeft="50px" Paddings-PaddingRight="50px">
        <Paddings PaddingLeft="50px" PaddingRight="50px"></Paddings>
    </TabStyle>
    <ContentStyle>
        <Paddings PaddingLeft="20px" />
    </ContentStyle>

    <TabPages>
        <dx:TabPage Text=" New Request Type ">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl1" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Theme="SoftOrange">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="RequestType" ColCount="3" GroupBoxDecoration="None" UseDefaultPaddings="false" >
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="Request Type " >
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="RequestTypeTxt" Font-Size="X-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>


                                          <dx:LayoutItem Caption="Description :" >
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="DescriptionTxt" Font-Size="X-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>

                                          <dx:LayoutItem Caption="IsActive :">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxCheckBox runat="server" ID="IsActivechechk" Font-Size="X-Small" Theme="Default">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxCheckBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>

                                                <dx:ASPxButton ID="bSave" runat="server" Text="Save" Width="100" Theme="Default" OnClick="bSave_Click" >
                                                    <Image IconID="save_saveall_16x16">
                                                    </Image>
                                                </dx:ASPxButton>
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


        <dx:TabPage Text="Request Type List">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl3" runat="server">
           <dx:ASPxGridView ID="GridView" runat="server" Theme="SoftOrange" Width="100%"
    KeyFieldName="RequestTypeId" Font-Size="X-Small" AutoGenerateColumns="False" OnRowUpdating="GridView_RowUpdating" >
    <SettingsBehavior AutoExpandAllGroups="true" />

    <Settings HorizontalScrollBarMode="Visible" VerticalScrollBarMode="Visible" VerticalScrollableHeight="450" />
    <Settings ShowFilterRow="false" ShowGroupPanel="True" ShowHeaderFilterButton="True" />
    <SettingsPager Mode="ShowPager" />
    <SettingsPopup>
        <FilterControl AutoUpdatePosition="true"></FilterControl>
    </SettingsPopup>
    <SettingsPager PageSize="100" Mode="ShowPager" />
                   <SettingsEditing Mode="Batch" />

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

        <dx:GridViewDataTextColumn FieldName="RequestTypeId"  Caption="Ticket_ID" ReadOnly="true"  Visible="false"  Width="00"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="RequestTypeName" Caption="Request Type " Width="300" ></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" Width="300"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="CreatedByFullName" Caption="Created By" ReadOnly="true" Width="300"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="CreatedOn" Caption="Created On" ReadOnly="true" Width="200">
            <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
        </dx:GridViewDataTextColumn>
           <dx:GridViewDataCheckColumn FieldName="IsActive" Caption="Is Active"   ></dx:GridViewDataCheckColumn>
        </Columns>

   
    <SettingsCustomizationDialog Enabled="true" />
    <SettingsExport EnableClientSideExportAPI="true" ExcelExportMode="WYSIWYG" />
  
</dx:ASPxGridView>

                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>
    </TabPages>
</dx:ASPxPageControl>