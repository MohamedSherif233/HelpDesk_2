<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PrintRequest.aspx.cs" Inherits="HelpDesk_v1.PrintRequest" %>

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
              <dx:ASPxFormLayout runat="server" ID="ASPxFormLayout1" Font-Size="Small" Font-Bold="true"  Width="100%">
            <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
            <Items>
                <dx:LayoutGroup Caption="Request" ColCount="2" GroupBoxDecoration="None" UseDefaultPaddings="false" >
                    <GroupBoxStyle>
                        <Caption Font-Bold="true" />
                    </GroupBoxStyle>
                    <Items>
                        <dx:LayoutItem Caption="Request NO">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="RequestNOTxt" runat="server"  ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="State">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="StateTxt" runat="server"  ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Created By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="CreatedbyTxt" runat="server"  ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Created On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="CreatedOnTxt" runat="server"  ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Modify By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ModifyByTxt" runat="server"  ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Modify On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ModifyOnTxt" runat="server"  ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                                              <dx:LayoutItem Caption="Approved By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ApprovedbyTxt" runat="server"  ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Approved On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="ApprovedOnTxt" runat="server" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>

                                  <dx:LayoutItem Caption="Rejected By">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="RejectedbyTxt" runat="server" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                        <dx:LayoutItem Caption="Rejected On">
                            <LayoutItemNestedControlCollection>
                                <dx:LayoutItemNestedControlContainer>
                                    <dx:ASPxTextBox ID="RejectedOnTxt" runat="server" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                    </dx:ASPxTextBox>
                                </dx:LayoutItemNestedControlContainer>
                            </LayoutItemNestedControlCollection>
                        </dx:LayoutItem>
                   <dx:LayoutItem Caption="Request Type" >
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="RequestType" runat="server" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">

                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="priority" Paddings-PaddingTop="0px">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox ID="Priority" runat="server" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    </Items>
                </dx:LayoutGroup>
            </Items>
        </dx:ASPxFormLayout>
        <br />
       <dx:ASPxFormLayout runat="server" ID="FormLayout1" CssClass="formLayout" Font-Size="Small" Font-Bold="true" Theme="Office365" BackColor="White" Width="100%">
        <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="700" />
        <Items>
            <dx:LayoutGroup Caption="New Request" ColCount="2" GroupBoxDecoration="None" UseDefaultPaddings="false" Paddings-PaddingTop="0">
                <Paddings PaddingTop="0px"></Paddings>
                <GroupBoxStyle>
                    <Caption Font-Bold="true" Font-Size="x-Small" />
                </GroupBoxStyle>
                <Items>
                    <dx:LayoutItem Caption="Title" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxTextBox runat="server" ID="RequestTitle" Height="2pc" ReadOnly="true" Border-BorderStyle="None" BorderBottom-BorderStyle="Solid" Font-Size="Small">
                                </dx:ASPxTextBox>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Description" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
<%--                                <dx:ASPxMemo ID="DescriptionTxt" runat="server" Rows="10" Font-Size="Small"  ReadOnly="true">
                                </dx:ASPxMemo>--%>
                            <div class="print-wrapper">
                                        <asp:Literal ID="LitDescription" runat="server" ></asp:Literal>
                                    </div>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="Notes :" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
<%--                                <dx:ASPxMemo ID="NotesTxt" runat="server" Rows="10"  Font-Size="Small"  ReadOnly="true" >
                                </dx:ASPxMemo>--%>

                                                                   <div class="print-wrapper">
                                        <asp:Literal ID="LitNotes" runat="server" ></asp:Literal>
                                    </div>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                                <dx:ASPxLabel ID="ErrorLabel" runat="server" Text="" ForeColor="Red" Font-Size="1pc"></dx:ASPxLabel>
                                <dx:ASPxLabel ID="SuccessLabel" runat="server" Text="" ForeColor="green" Font-Size="1pc"></dx:ASPxLabel>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>

                                        <dx:LayoutItem Caption="Involved Parties" Width="100%">
                                            <LayoutItemNestedControlCollection>
                                                <dx:LayoutItemNestedControlContainer>
                                                     <dx:ASPxTokenBox ID="InvolvedPartiesLst" runat="server" IncrementalFilteringMode="Contains" Width="100%" Theme="Default">
                                                     </dx:ASPxTokenBox>

                                                <dx:ASPxLabel ID="InvolvedPartieschecK" runat="server" Text="" Font-Size="1pc"></dx:ASPxLabel>
                                                </dx:LayoutItemNestedControlContainer>
                                            </LayoutItemNestedControlCollection>
                               </dx:LayoutItem>
                    <dx:LayoutItem Caption="Attachments" Width="100%">
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                      <dx:ASPxGridView ID="GridViewFiles" runat="server" Theme="Metropolis" Font-Size="X-Small" AutoGenerateColumns="False" KeyFieldName="UploadedFileID">
                                    <ClientSideEvents RowDblClick="onRowDblClick" />
                                    <Columns>
                                        <dx:GridViewDataTextColumn FieldName="UploadedFileID" Caption="UploadedFileID" Visible="false" />
                                        <dx:GridViewDataTextColumn FieldName="FileName" Caption="File Name" />
                                        <dx:GridViewDataTextColumn FieldName="HashFileName" Caption="Hash File Name" />
                                        <dx:GridViewDataTextColumn FieldName="Extension" Caption="Extension" />
                                        <dx:GridViewDataTextColumn FieldName="CreatedDate" Caption="Created On" >
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                        </dx:GridViewDataTextColumn>
                                    </Columns>
                                </dx:ASPxGridView>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                    <dx:LayoutItem Caption="" Width="100%" >
                        <LayoutItemNestedControlCollection>
                            <dx:LayoutItemNestedControlContainer>
                            </dx:LayoutItemNestedControlContainer>
                        </LayoutItemNestedControlCollection>
                    </dx:LayoutItem>
                </Items>
            </dx:LayoutGroup>
        </Items>
    </dx:ASPxFormLayout>
  
 

<dx:ASPxFormLayout runat="server" ID="ASPxFormLayout3" Font-Size="x-Small" Font-Bold="true" Width="100%">

    <SettingsAdaptivity AdaptivityMode="SingleColumnWindowLimit" SwitchToSingleColumnAtWindowInnerWidth="500" />
    <Items>
        <dx:LayoutGroup Caption="Request Details" ColCount="1" GroupBoxDecoration="Default" UseDefaultPaddings="false" Paddings-PaddingTop="10">
            <Paddings PaddingTop="0px"></Paddings>
            <GroupBoxStyle>
                <Caption Font-Bold="true" />
            </GroupBoxStyle>
            <Items>
                <dx:LayoutItem Caption="">
                    <LayoutItemNestedControlCollection>
                        <dx:LayoutItemNestedControlContainer>
                            <dx:ASPxGridView ID="GridRequestDetails" runat="server" EnableRowsCache="false" Width="100%"
                                Theme="Metropolis" Font-Size="x-Small" OnRowInserting="GridRequestDetails_RowInserting"
                                OnRowUpdating="GridRequestDetails_RowUpdating"
                                OnRowDeleting="GridRequestDetails_RowDeleting" KeyFieldName="RequestDetail_ID">
                                <Columns>
                                    <dx:GridViewDataTextColumn FieldName="Description" Caption="Description" Width="500">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Note" Caption="Note" Width="100">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Createdby" Caption="Createdby" />
                                    <dx:GridViewDataTextColumn FieldName="CreatedOn" Caption="Created On" Width="100" ReadOnly="true">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="Modifyby" Caption="Modifyby" />
                                    <dx:GridViewDataTextColumn FieldName="ModifyOn" Caption="Modify On" Width="100" ReadOnly="true">
                                        <PropertiesTextEdit DisplayFormatString="dd/MM/yyyy hh:mm:ss tt" />
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataTextColumn FieldName="StateTxt" Caption="State" Width="100">
                                    </dx:GridViewDataTextColumn>
                                    <dx:GridViewDataCheckColumn Width="20" Caption="IsDone" FieldName="IsDone" Visible="false">
                                    </dx:GridViewDataCheckColumn>
                                </Columns>
                                <Settings VerticalScrollableHeight="594" />
                            </dx:ASPxGridView>
                        </dx:LayoutItemNestedControlContainer>
                    </LayoutItemNestedControlCollection>
                </dx:LayoutItem>
            </Items>
        </dx:LayoutGroup>
    </Items>
</dx:ASPxFormLayout>

        <dx:ASPxTextBox ID="RequestID" runat="server" Width="170px" ReadOnly="true" Visible="false"></dx:ASPxTextBox>


        
    </form>
</body>
</html>
