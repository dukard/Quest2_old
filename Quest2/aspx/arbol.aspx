<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="arbol.aspx.cs" Inherits="Quest2.aspx.arbol" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>  
    <link href="../css/screen.css" rel="stylesheet" media="screen" />
    <link href="../css/jquery.treetable.css"rel="stylesheet" type="text/css" />
    <link href="../css/treetable.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-1.10.2.js"></script>
    <script src="../js/jquery-ui3"></script>
    <script type="text/javascript" src="../js/treetable.js"></script>

            <script type="text/javascript">
                var x;
                x = $(document);
                x.ready(def_eventos);

                function def_eventos() {

                    $("#pan1").css({
                        "width": (((screen.width) * 80) / 100),
                        "height": (((screen.height) * 75) / 100)
                    });

                    $("#example-advanced").treetable({ expandable: true });

                    // Highlight selected row
                    $("#example-advanced tbody tr").mousedown(function () {
                        $("tr.selected").removeClass("selected");
                        $(this).addClass("selected");
                    });

                    // Drag & Drop Example Code
                    /*$("#example-advanced .file, #example-advanced .folder").draggable({
                        helper: "clone",
                        opacity: .75,
                        refreshPositions: true, // Performance?
                        revert: "invalid",
                        revertDuration: 300,
                        scroll: true
                    });*/

                    $("#example-advanced .folder").each(function () {
                        $(this).parents("tr").droppable({
                            accept: ".file, .folder",
                            drop: function (e, ui) {
                                var droppedEl = ui.draggable.parents("tr");
                                $("#example-advanced").treetable("move", droppedEl.data("ttId"), $(this).data("ttId"));
                            },
                            hoverClass: "accept",
                            over: function (e, ui) {
                                var droppedEl = ui.draggable.parents("tr");
                                if (this != droppedEl[0] && !$(this).is(".expanded")) {
                                    $("#example-advanced").treetable("expandNode", $(this).data("ttId"));
                                }
                            }
                        });
                    });

                    $("form#reveal").submit(function () {
                        var nodeId = $("#revealNodeId").val()

                        try {
                            $("#example-advanced").treetable("reveal", nodeId);
                        }
                        catch (error) {
                            alert(error.message);
                        }

                        return false;
                    });
                }
    </script>

  
</head>
<body>
    <form id="form1" runat="server">
        <asp:Panel  runat="server" ScrollBars="Auto" ID="pan1">

            <% pedazo1(); %>

    
        </asp:Panel>
            
    </form>


    

</body>
</html>
