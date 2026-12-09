<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintTicket.aspx.cs" Inherits="HelpDesk_v1.PrintTicket" %>

<%@ Register Assembly="DevExpress.Web.ASPxHtmlEditor.v21.1, Version=21.1.3.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxHtmlEditor" TagPrefix="dx" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>

<body>
    <style>
        .print-wrapper {
            width: 100% !important;
            overflow: visible !important;
        }

            .print-wrapper * {
                max-width: 100% !important;
                overflow: visible !important;
                box-sizing: border-box;
                word-break: break-word;
                overflow-wrap: break-word;
            }

            .print-wrapper table {
                width: 100% !important;
                table-layout: fixed !important;
            }

            .print-wrapper td,
            .print-wrapper th {
                word-break: break-word;
            }
    </style>
    <form id="form1" runat="server">
        <div style="display: flex; align-items: center; justify-content: space-between;">
            <div style="display: flex; flex-direction: column;">
                <h5 style="margin: 0;">Giza Cable Industries </h5>
                <h5 style="margin: 0;">Digital Transformation - HelpDesk</h5>
            </div>
            <img src="Content/img/logo.png" alt="Logo" style="height: 50px;">
        </div>

        <dx:ASPxFormLayout runat="server" ID="formLayout" CssClass="formLayout" Font-Size="Small" Font-Bold="true" BackColor="White" Width="100%" Height="15%">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
            <Items>
                <dx:LayoutGroup Caption="Ticket Details" ColCount="2" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                    <Paddings PaddingTop="0px"></Paddings>
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="Ticket ID">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="Ticket_ID" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>


                        <dx:LayoutItem Caption="Business Unit">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="BusinessUnit" runat="server" Font-Size="Small" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Department">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="Department" runat="server" Font-Size="Small" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Requested By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="Requestedby" runat="server" Font-Size="Small" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Ticket NO">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="Ticket_NO" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Reopen Ticket NO">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="ReopenTicketNOTxt" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="State">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="State" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Created By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="CreatedBy" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Created On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="CreatedOn" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Modify By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="ModifyBy" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Modify On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="ModifyOn" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Approved by">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="Approvedby" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Approved On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="ApprovedOn" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Category">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="categoryTxt" runat="server" Font-Size="Small" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid"></dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Sub Category">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="SubCategoryTxt" runat="server" Font-Size="Small" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid"></dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="To Department" Visible="false">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ToDepartment" runat="server" Font-Size="Small" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Priority">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="Priority" runat="server" Font-Size="Small" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Start Date">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="StartDateTxt" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                    <dx:ASPxDateEdit runat="server" ID="StartDate" Visible="false" DateOnError="Null" Font-Size="Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid">
                                        <TimeSectionProperties Visible="True" />
                                    </dx:ASPxDateEdit>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Due Date">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="DueDateTxt" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                        <Border BorderStyle="None"></Border>
                                    </dx:ASPxTextBox>
                                    <dx:ASPxDateEdit runat="server" ID="DueDate" Visible="false" DateOnError="Null" Font-Size="Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid">
                                        <TimeSectionProperties Visible="True" />
                                    </dx:ASPxDateEdit>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>

        <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout3" CssClass="formLayout" Font-Size="Small" Font-Bold="true" BackColor="White">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
            <Items>
                <dx:LayoutGroup Caption="" ColCount="1" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                    <Paddings PaddingTop="0px" PaddingBottom="0px"></Paddings>
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>

                        <dx:LayoutItem Caption="Subject" Width="100%">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox runat="server" ID="Subject" Font-Size="Small" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                            <Paddings PaddingTop="20px"></Paddings>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Description" Paddings-PaddingTop="20px">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxMemo ID="DescriptionTxt" runat="server" Rows="10" Font-Size="Small" ReadOnly="true" Visible="false">
                                    </dx:ASPxMemo>
                                    <%--                                    <dx:ASPxHtmlEditor ID="Description" runat="server" Width="100%"  Font-Size="Small" Enabled="false" ></dx:ASPxHtmlEditor>--%>
                                    <div class="print-wrapper">
                                        <asp:Literal ID="litDescription" runat="server"></asp:Literal>
                                    </div>



                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>

                            <Paddings PaddingTop="20px"></Paddings>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Notes">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
<%--                                    <dx:ASPxMemo ID="Notes" runat="server" Rows="8" Font-Size="Small" Enabled="false">
                                    </dx:ASPxMemo>--%>
                                    <div class="print-wrapper">
                                        <asp:Literal ID="LitNotes" runat="server" ></asp:Literal>
                                    </div>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Assign To">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxListBox ID="AssignToListBox" runat="server"  Font-Size="Small" Height="90px" EnableScrolling="True" Enabled="true"></dx:ASPxListBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
        <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout7" CssClass="formLayout" Font-Size="Small" Font-Bold="true">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
            <Items>
                <dx:LayoutGroup Caption="Lead Time" ColCount="4" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                    <Paddings PaddingTop="0px"></Paddings>
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxLabel ID="Days" runat="server" Font-Size="Small" Font-Bold="true"></dx:ASPxLabel>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxLabel ID="Hours" runat="server" Font-Size="Small" Font-Bold="true"></dx:ASPxLabel>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxLabel ID="Minutes" runat="server" Font-Size="Small" Font-Bold="true"></dx:ASPxLabel>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxLabel ID="Seconds" runat="server" Font-Size="Small" Font-Bold="true"></dx:ASPxLabel>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
        <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout8" CssClass="formLayout" Font-Size="Small" Font-Bold="true">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
            <Items>
                <dx:LayoutGroup Caption="Schedule Time" ColCount="4" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="Start Date" Visible="false">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxDateEdit runat="server" ID="StartDateForLeadtime" DateOnError="Null" ReadOnly="true" Font-Size="Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
                                        <TimeSectionProperties Visible="True" />
                                        <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                            <RequiredField IsRequired="True"></RequiredField>
                                        </ValidationSettings>
                                    </dx:ASPxDateEdit>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="End Date" Visible="false">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxDateEdit runat="server" ID="EndDateForLeadtime" DateOnError="Null" ReadOnly="true" Font-Size="Small" EditFormat="Custom" EditFormatString="dd/MM/yyyy hh:mm:ss tt">
                                        <TimeSectionProperties Visible="True" />
                                        <ValidationSettings RequiredField-IsRequired="true" Display="Dynamic">
                                            <RequiredField IsRequired="True"></RequiredField>
                                        </ValidationSettings>
                                    </dx:ASPxDateEdit>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Days">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxLabel ID="LeadtimeDays" Text="Days" runat="server" Font-Size="Small" Font-Bold="true"></dx:ASPxLabel>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Hours">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxLabel ID="LeadtimeHours" Text="Hours" runat="server" Font-Size="Small" Font-Bold="true"></dx:ASPxLabel>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                        <dx:LayoutItem Caption="Minutes">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxLabel ID="LeadtimeMinutes" Text="Minutes" runat="server" Font-Size="Small" Font-Bold="true"></dx:ASPxLabel>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Seconds">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxLabel ID="LeadtimeSeconds" Text="Seconds" runat="server" Font-Size="Small" Font-Bold="true"></dx:ASPxLabel>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
        <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" CssClass="formLayout" Font-Size="Small" Font-Bold="true">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
            <Items>
                <dx:LayoutGroup Caption="Attachments " ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxGridView ID="GridViewFiles" runat="server" Font-Size="Small">
                                        <SettingsPopup>
                                            <FilterControl AutoUpdatePosition="False"></FilterControl>
                                        </SettingsPopup>
                                        <Columns>
                                            <dx:GridViewDataTextColumn FieldName="FileName" Caption="File Name" />
                                            <dx:GridViewDataTextColumn FieldName="HashFileName" Caption="Hash File Name" />
                                            <dx:GridViewDataTextColumn FieldName="Extension" Caption="Extension" />
                                            <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created Date" />
                                        </Columns>
                                    </dx:ASPxGridView>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
        <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout4" CssClass="formLayout" Font-Size="Small">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
            <Items>
                <dx:LayoutGroup Caption="Conversations" ColCount="1" GroupBoxDecoration="HeadingLine" UseDefaultPaddings="false" Paddings-PaddingTop="10">
                    <Paddings PaddingTop="10px"></Paddings>
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxCardView ID="CardView" ClientInstanceName="cardView" runat="server" KeyFieldName="ID" Font-Size="Small" EnableCardsCache="false" Width="100%">
                                        <SettingsBehavior AllowSort="True" />
                                        <SettingsPager EnableAdaptivity="true" Visible="True" />
                                        <SettingsSearchPanel Visible="false" />
                                        <SettingsPopup>
                                            <FilterControl AutoUpdatePosition="False" />
                                        </SettingsPopup>
                                        <SettingsExport ExportSelectedCardsOnly="False" />
                                        <Columns>
                                            <dx:CardViewTextColumn FieldName="Ticket_ID" Visible="false" />
                                            <dx:CardViewTextColumn FieldName="Reply_ID" Visible="false" />
                                            <dx:CardViewTextColumn FieldName="CreatedBy" Caption="Reply By" />
                                            <dx:CardViewDateColumn FieldName="CreatedDate" Caption="Reply Date" SortOrder="Ascending">
                                                <DataItemTemplate>
                                                    <dx:ASPxLabel runat="server" Text='<%# Eval("CreatedDate", "{0:dd/MM/yyyy hh:mm:ss tt}") %>' />
                                                </DataItemTemplate>
                                            </dx:CardViewDateColumn>
                                            <dx:CardViewMemoColumn FieldName="Reply" />
                                            <dx:CardViewHyperLinkColumn FieldName="HashFileName" Caption="Attachment" VisibleIndex="5">
                                                <DataItemTemplate>
                                                    <dx:ASPxHyperLink runat="server" Visible='<%# Eval("HashFileName") != null %>' Text="Download File"
                                                        NavigateUrl='<%# "~/Attachments/HelpDesk/Reply/" + Eval("HashFileName") %>' Target="_blank" />
                                                </DataItemTemplate>
                                            </dx:CardViewHyperLinkColumn>
                                        </Columns>

                                        <CardLayoutProperties ColCount="1">
                                            <Items>
                                                <dx:CardViewColumnLayoutItem ColumnName="Ticket_ID" Visible="false" />
                                                <dx:CardViewColumnLayoutItem ColumnName="Reply_ID" Visible="false" />
                                                <dx:CardViewColumnLayoutItem ColumnName="CreatedBy" Caption="Reply By" />
                                                <dx:CardViewColumnLayoutItem ColumnName="CreatedDate" Caption="Reply Date" />
                                                <dx:CardViewColumnLayoutItem ColumnName="Reply" />
                                                <dx:CardViewColumnLayoutItem ColumnName="HashFileName" Caption="File" />
                                            </Items>
                                        </CardLayoutProperties>

                                        <SettingsPager EnableAdaptivity="true">
                                            <SettingsTableLayout ColumnCount="1" />
                                        </SettingsPager>
                                    </dx:ASPxCardView>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>

        <dx:ASPxTextBox ID="TicketID" runat="server" Width="170px" Visible="false" ReadOnly="true"></dx:ASPxTextBox>
    </form>
</body>
</html>
