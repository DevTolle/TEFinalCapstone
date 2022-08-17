<template>
  <div class="add-card-body">
    <h1 id="deck-name">{{deck.deckName}}</h1>
    <div class="add-card-btn">
      <button v-on:click="goToCreateCard()" type="button" class="btn question-list-btn">
        Add a Card
      </button>
      <button v-on:click="startStudySession()" type="button" class="btn question-list-btn">
        Start study session
      </button>
    </div>
    <div class="card-holder">
      <div
        v-for="card of cardsByDeck"
        v-bind:key="card.id"
        class="card"
      >
        <div class="fit-this">
          <h4 class="card-title" v-show="!card.isFlipped">
            {{ card.question }}
          </h4>
        </div>
        <div class="back-this">
        <h4 class="card-title" v-show="card.isFlipped">{{ card.answer }}</h4>
        </div>
        <div class="buttons">
          <button
            type="button"
            class="btn card-btn"
            v-on:click="card.isFlipped = !card.isFlipped"
          >
            Flip
          </button>
          <button
            type="button"
            class="btn btn-delete card-btn"
            @click="deleteCard(card.cardId)"
          >
            Delete Card
          </button>
          <button
            v-on:click="goToModifyCard(card.cardId)"
            class="btn card-btn"
          >
            Edit Card
          </button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import CardService from "../services/CardService.js";
import DeckService from "../services/DeckService.js"
export default {
  data() {
    return {
      cardsByDeck: [],
      deck: {}
    };
  },
  props: {
    confirmed: Boolean,
  },
  methods: {
    deleteCard(id) {
      this.confirmed = confirm("Are you sure you want delete this card?");
      if (this.confirmed === true) {
        CardService.deleteCard(id);
        this.$router.push({ name: "home" });
      } else {
        alert("This card will not be deleted!");
      }
    },
    goToCreateCard() {
      this.$router.push({ name: "addCard", params: { id: this.currentDeck } });
    },
    goToModifyCard(id) {
      this.$router.push({ name: "modifyCard", params: { id: id } });
    },
    pullCurrentDecks() {
      CardService.getCardsByDeck(this.$route.params.id).then((response) => {
        if (response.status == 200) {
          this.cardsByDeck = response.data;
        }
      });
    },
    startStudySession() {
      this.$router.push({ name: "studySession" });
    },
  },
  computed: {
    currentDeck() {
      return this.$route.params.id;
    },
  },
  created() {
    CardService.getCardsByDeck(this.$route.params.id).then((response) => {
      if (response.status == 200) {
        this.cardsByDeck = response.data;
      }
      this.$store.commit("RESET_RESULTS");
      this.$store.commit("SET_CARDS", this.cardsByDeck);

      this.$store.commit("STORE_LAST_SESSION", this.$route.params.id);
    });
    DeckService.getDeck(this.$route.params.id).then((response) => {
      if(response.status == 200){
        this.deck = response.data;
      }
      this.$store.commit("STORE_DECK_NAME", this.deck);
    })
  },
  DOMContentLoaded() {
    this.pullCurrentDecks();
  },
};
</script>


<style scoped>
.card-title {
  text-align: center;
  max-width: max-content;
}

/*.card {
  text-align: center;
  height: 350px;
  min-width: 450px;
  overflow-wrap: break-word;
}*/
.buttons {
  display: flex;
  justify-content: space-around;
  
}
/*
#flip {
  justify-self: left;
  padding-left: 30px;
  padding-right: 30px;
  text-align: center;
  height: fit-content;
  /* width: fit-content; 
}
#edit {
  /* height: fit-content; 
  /* width: fit-content; 
  justify-self: right;
  padding-left: 30px;
  padding-right: 30px;
  text-align: center;
}
  #delete {
    background-color: red;
    /* height: fit-content; 
    /* width: fit-content; 
  }*/
.card-holder {
  display: flex;
  justify-content: space-evenly;
  min-width: fit-content;
}

.add-card-btn {
  display: flex;
  justify-content: center;
}

.btn-delete {
  background-color: red;
}
.fit-this {
  display: flex;
  overflow-wrap: break-word;
  overflow: auto;
  max-width: fit-content;
  text-align: center;
  align-self: center;
}
.back-this {
  display: flex;
  overflow-wrap: break-word;
  overflow: auto;
  max-width: fit-content;
  text-align: center;
  align-self: center;
  vertical-align: top;
}

#deck-name {
  margin-top: 50px;
  margin-bottom: 50px;
  text-align: center;
}
</style>