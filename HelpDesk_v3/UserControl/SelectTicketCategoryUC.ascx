<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="SelectTicketCategoryUC.ascx.cs" Inherits="HelpDesk_v1.UserControl.SelectTicketCategoryUC" %>

<dx:ASPxPopupControl ID="PopupControl1" runat="server" ShowOnPageLoad="false" ClientInstanceName="modal1" HeaderText="Select ticket category" CloseOnEscape="true" CloseAction="CloseButton" ShowFooter="true" Font-Bold="true" Font-Size="Small">
    <ContentStyle Paddings-Padding="0" Paddings-PaddingTop="0">
        <Paddings Padding="0px" PaddingTop="0px" PaddingLeft="0%" PaddingBottom="0px"></Paddings>
    </ContentStyle>
    <SettingsAdaptivity Mode="Always" VerticalAlign="WindowTop" MaxWidth="90%" MaxHeight="100%" />
    <ContentCollection>
        <dx:PopupControlContentControl>
            <dx:ASPxGridView ID="GridView" runat="server" Theme="MaterialCompact" OnHtmlDataCellPrepared="GridView_HtmlDataCellPrepared"
                KeyFieldName="Ticket_Id" Font-Size="Small" Font-Bold="true" AutoGenerateColumns="False" Width="100%">
                <Settings VerticalScrollBarMode="Auto" />
                <SettingsBehavior AutoExpandAllGroups="false" />
                <Settings ShowGroupPanel="True" />
                <SettingsSearchPanel Visible="True" />
                <Settings VerticalScrollableHeight="450" />
                <SettingsPager PageSize="50" />

                <Columns>

                    <dx:GridViewDataTextColumn FieldName="CategoryId" Caption="CategoryId" Visible="false"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="CategoryName" Caption="Category" SortOrder="Descending" GroupIndex="0"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataTextColumn FieldName="SubCategoryId " Caption="SubCategoryId" Visible="false"></dx:GridViewDataTextColumn>
                    <dx:GridViewDataHyperLinkColumn
                        FieldName="SubCategoryName"
                        Caption="Subcategory"
                        PropertiesHyperLinkEdit-NavigateUrlFormatString="javascript:void(0)">
                    </dx:GridViewDataHyperLinkColumn>
                </Columns>
                <GroupSummary>
                    <dx:ASPxSummaryItem FieldName="ProductAmount" SummaryType="Sum" />
                    <dx:ASPxSummaryItem FieldName="CompanyName" SummaryType="Count" />
                </GroupSummary>
            </dx:ASPxGridView>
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
                         
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
    </FooterTemplate>
</dx:ASPxPopupControl>