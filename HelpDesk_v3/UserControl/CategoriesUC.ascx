<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CategoriesUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.CategoriesUC" %>

<script src="../Content/js/sweetalert/JavaScript.js"></script>
<h4 style="margin:0% ; padding:0% ; background-color : gainsboro ">New Category</h4>

<dx:ASPxPageControl ID="ASPxPageControl1" runat="server" Width="100%" Height="350px"
    CssClass="dxtcFixed dxtcAligned horizontal-center-aligned" TabAlign="Justify" ActiveTabIndex="0" EnableTabScrolling="True" Theme="Default">
    <TabStyle Paddings-PaddingLeft="50px" Paddings-PaddingRight="50px">
        <Paddings PaddingLeft="50px" PaddingRight="50px"></Paddings>
    </TabStyle>
    <ContentStyle>
        <Paddings PaddingLeft="20px" />
    </ContentStyle>

    <TabPages>
        <dx:TabPage Text="Category ">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl1" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="New Category" ColCount="3" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="Category :" Paddings-PaddingTop="5px">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="Category" Font-Size="X-Small">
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

                                                <dx:ASPxButton ID="bSaveCategory" runat="server" Text="Save" Width="60" Theme="Default" OnClick="bSaveCategory_Click">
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


        <dx:TabPage Text="Sub Category">
            <ActiveTabStyle >
            </ActiveTabStyle>
            <ContentCollection>
                <dx:ContentControl ID="ContentControl3" runat="server">
                    <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout2" CssClass="formLayout" Theme="Default">
                        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
                        <Items>
                            <dx:LayoutGroup Caption="New Sub Category" ColCount="3" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                                <Paddings PaddingTop="10px"></Paddings>
                                <GroupBoxStyle>
                                    <Caption Font-Bold="true" />
                                </GroupBoxStyle>
                                <Items>
                                    <dx:LayoutItem Caption="Category">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxComboBox ID="LitCategory" runat="server" Font-Size="X-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxComboBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="Sub Category :">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxTextBox runat="server" ID="SubCategory" Font-Size="X-Small">
                                                    <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                                        <RequiredField IsRequired="True"></RequiredField>
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </dx:LayoutItemNestedControlContainer>
                                        </LayoutItemNestedControlCollection>
                                    </dx:LayoutItem>
                                    <dx:LayoutItem Caption="">
                                        <LayoutItemNestedControlCollection>
                                            <dx:LayoutItemNestedControlContainer>
                                                <dx:ASPxButton ID="bSaveSubCategory" runat="server" Text="Save" Width="60" Theme="Default" OnClick="bSaveSubCategory_Click">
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
    </TabPages>
</dx:ASPxPageControl>