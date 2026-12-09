<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="IssueTypesUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.IssueTypesUC" %>


<script src="../Content/js/sweetalert/JavaScript.js"></script>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">Issue Types</h4>

<dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" Height="350px"
    CssClass="dxtcFixed dxtcAligned horizontal-center-aligned" TabAlign="Justify" ActiveTabIndex="0" EnableTabScrolling="True" Theme="Default">
    <TabStyle Paddings-PaddingLeft="50px" Paddings-PaddingRight="50px">
        <Paddings PaddingLeft="50px" PaddingRight="50px"></Paddings>
    </TabStyle>
    <ContentStyle>
        <Paddings PaddingLeft="20px" />
    </ContentStyle>

    <TabPages>
        <dx:TabPage Text=" New Issue Type ">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl1" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Theme="SoftOrange">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="New Issue Type" ColCount="1" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="Issue Type " Paddings-PaddingTop="5px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="IssueTypeTxt" Font-Size="X-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="5px"></Paddings>
                                    </dx:LayoutItem>


                                          <dx:LayoutItem Caption="Description :" Paddings-PaddingTop="5px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxMemo runat="server" ID="DescriptionTxt" Rows="10" Font-Size="X-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxMemo>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="5px"></Paddings>
                                    </dx:LayoutItem>
                                          <dx:LayoutItem Caption="Message :" Paddings-PaddingTop="5px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxMemo runat="server" ID="MessageTxt" Rows="10" Font-Size="X-Small">
                                           
                                                </dx:ASPxMemo>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                        <Paddings PaddingTop="5px"></Paddings>
                                    </dx:LayoutItem> 
                                    <dx:LayoutItem Caption="Days :" Paddings-PaddingTop="5px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="DaysTxt"  Font-Size="X-Small">
                                                    <MaskSettings Mask="########" AllowMouseWheel="false" />
                                               <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="5px"></Paddings>
                                    </dx:LayoutItem>    
                                    <dx:LayoutItem Caption="Hours :" Paddings-PaddingTop="5px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="HoursTxt"  Font-Size="X-Small">
                                                        <MaskSettings Mask="########" AllowMouseWheel="false" />
                                               <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="5px"></Paddings>
                                    </dx:LayoutItem>

                                    <dx:LayoutItem Caption="Minutes :" Paddings-PaddingTop="5px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="MinutesTxt"  Font-Size="X-Small">
                                                     <MaskSettings Mask="########" AllowMouseWheel="false" />
                                               <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                            <RequiredField IsRequired="True"></RequiredField>
                                                        </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="5px"></Paddings>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="" Paddings-PaddingTop="5px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>

                                                <dx:ASPxButton ID="bSave" runat="server" Text="Save" Width="100" Theme="Default" OnClick="bSave_Click" >
                                                    <Image IconID="save_saveall_16x16">
                                                    </Image>
                                                </dx:ASPxButton>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>

                                        <Paddings PaddingTop="5px"></Paddings>
                                    </dx:LayoutItem>
                                </Items>
                            </dx:LayoutGroup>
                        </Items>
                    </dx:ASPxFormLayout>
                </dx:ContentControl>
            </ContentCollection>
        </dx:TabPage>


        <dx:TabPage Text="Issue Types List">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl3" runat="server">
   <dx:ASPxGridView ID="GridView" runat="server" Theme="SoftOrange" Width="100%"
    KeyFieldName="IssueTypeId" Font-Size="X-Small" AutoGenerateColumns="False"  OnRowUpdating="GridView_RowUpdating"
    OnRowDeleting="GridView_RowDeleting">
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
        <dx:GridViewDataTextColumn FieldName="IssueTypeId"  Caption="IssueTypeId" ReadOnly="true"  Visible="false" ></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="IssueTypeName" Caption="Issue Type" Width="200"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" Width="300"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Message" Caption="Message" Width="300"></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Days" Caption="Days" ></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Hours" Caption="Hours" ></dx:GridViewDataTextColumn>
        <dx:GridViewDataTextColumn FieldName="Minutes" Caption="Minutes" ></dx:GridViewDataTextColumn>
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